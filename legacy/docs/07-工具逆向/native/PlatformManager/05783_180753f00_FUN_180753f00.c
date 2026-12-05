
void FUN_180753f00(undefined8 param_1,longlong param_2)

{
  longlong lVar1;
  longlong *plVar2;
  code *pcVar3;
  longlong *plVar4;
  
  plVar4 = *(longlong **)(param_2 + 0x20);
  if (plVar4 != *(longlong **)(param_2 + 0x60)) {
    lVar1 = *(longlong *)(param_2 + 0x50);
    do {
      plVar2 = *(longlong **)(*(longlong *)(param_2 + 0x58) + 8);
      *(longlong *)plVar2[1] = *plVar2;
      *(longlong *)(*plVar2 + 8) = plVar2[1];
      FUN_1805966b0(plVar2 + 6);
      __3_YAXPEAX_Z(plVar2[6]);
      if (0xf < (ulonglong)plVar2[5]) {
        __3_YAXPEAX_Z(plVar2[2]);
      }
      plVar2[5] = 0xf;
      plVar2[4] = 0;
      *(undefined1 *)(plVar2 + 2) = 0;
      __3_YAXPEAX_Z(plVar2);
      plVar2 = (longlong *)(lVar1 + 8);
      *plVar2 = *plVar2 + -1;
      plVar4 = (longlong *)*plVar4;
    } while (plVar4 != (longlong *)*(longlong *)(param_2 + 0x60));
  }
  func_0x0001807464e2(0,0);
  pcVar3 = (code *)swi(3);
  (*pcVar3)();
  return;
}

