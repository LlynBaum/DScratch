import { applyTransaction, TransactionResult } from "./renderEngine/transaction";
import { registerInput } from "./userInteraction/inputs";
import { registerLinks } from "./userInteraction/links";
import {getEditorSelection, registerSelection, setSelection, SelectionInfo} from "./selection";
import {registerMenu} from "./editorMenu";
import * as renderEngineApi from "./renderEngine/renderEngineApi";

interface Editor {
    bridgeReference: any;
    initialize: (dotNetRef: any) => void;
    applyTransaction: (transaction: TransactionResult) => void;
    getEditorSelection: () => SelectionInfo | null;
    getPageNumbers: renderEngineApi.GetPageNumbersFunc
    node: HTMLElement | null;
}

declare global {
    interface Window {
        editor: Editor;
        __dscratch_test__?: {
            setSelection: (selection: SelectionInfo) => void;
        };
    }
}

function initEditor(dotNetRef: any) {
    const editor = document.getElementById("doc-editor");
    window.editor.node = editor;
    window.editor.bridgeReference = dotNetRef;
    
    if (!editor) {
        console.error("There is no editor node.");
        return;
    }
    
    registerInput();
    registerSelection();
    registerMenu();
    registerLinks();
    
    const rootNode = editor.querySelector<HTMLElement>("[data-dnode-id='Root']");
    rootNode?.setAttribute("contenteditable", '');

    console.info("editor ready!");
}

window.editor = {
    bridgeReference: null,
    initialize: initEditor,
    applyTransaction: applyTransaction,
    getEditorSelection: getEditorSelection,
    getPageNumbers: renderEngineApi.getPageNumbers,
    node: null,
};

window.__dscratch_test__ = {
    setSelection: setSelection,
};
