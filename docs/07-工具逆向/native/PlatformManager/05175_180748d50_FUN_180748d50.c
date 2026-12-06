
void FUN_180748d50(undefined8 param_1,longlong param_2)

{
  longlong lVar1;
  longlong *plVar2;
  code *pcVar3;
  longlong lVar4;
  longlong *plVar5;
  
  FUN_1805966b0(*(undefined8 *)(param_2 + 0x60));
  lVar4 = 0;
  func_0x0001807464e2(0);
  FUN_18059f090(*(undefined8 *)(lVar4 + 0x50));
  lVar4 = 0;
  func_0x0001807464e2(0);
  plVar5 = *(longlong **)(lVar4 + 0x20);
  if (plVar5 != *(longlong **)(lVar4 + 0x60)) {
    lVar1 = *(longlong *)(lVar4 + 0x50);
    do {
      plVar2 = *(longlong **)(*(longlong *)(lVar4 + 0x58) + 8);
      *(longlong *)plVar2[1] = *plVar2;
      *(longlong *)(*plVar2 + 8) = plVar2[1];
      if (0xf < (ulonglong)plVar2[5]) {
        __3_YAXPEAX_Z(plVar2[2]);
      }
      plVar2[5] = 0xf;
      plVar2[4] = 0;
      *(undefined1 *)(plVar2 + 2) = 0;
      __3_YAXPEAX_Z(plVar2);
      plVar2 = (longlong *)(lVar1 + 8);
      *plVar2 = *plVar2 + -1;
      plVar5 = (longlong *)*plVar5;
    } while (plVar5 != (longlong *)*(longlong *)(lVar4 + 0x60));
  }
  func_0x0001807464e2(0,0);
  pcVar3 = (code *)swi(3);
  (*pcVar3)();
  return;
}

