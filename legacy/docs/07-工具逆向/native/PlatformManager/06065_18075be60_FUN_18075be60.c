
void FUN_18075be60(undefined8 param_1,longlong param_2)

{
  longlong lVar1;
  longlong *plVar2;
  code *pcVar3;
  longlong *plVar4;
  
  if (*(char *)((longlong)*(longlong **)(param_2 + 0x20) + 0x19) == '\0') {
    lVar1 = *(longlong *)(param_2 + 0x50);
    plVar4 = *(longlong **)(param_2 + 0x20);
    do {
      FUN_1806fe990(lVar1,plVar4[2]);
      plVar2 = (longlong *)*plVar4;
      if (*(longlong *)(lVar1 + 0x10) == 0) {
        free(plVar4);
      }
      plVar4 = plVar2;
    } while (*(char *)((longlong)plVar2 + 0x19) == '\0');
  }
  func_0x0001807464e2(0,0);
  pcVar3 = (code *)swi(3);
  (*pcVar3)();
  return;
}

