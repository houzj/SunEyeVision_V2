
void FUN_180749180(undefined8 param_1,longlong param_2)

{
  undefined8 uVar1;
  longlong *plVar2;
  code *pcVar3;
  longlong *plVar4;
  
  if (*(char *)((longlong)*(longlong **)(param_2 + 0x20) + 0x19) == '\0') {
    uVar1 = *(undefined8 *)(param_2 + 0x50);
    plVar4 = *(longlong **)(param_2 + 0x20);
    do {
      FUN_1805a1b70(uVar1,plVar4[2]);
      plVar2 = (longlong *)*plVar4;
      FUN_1805a4e40(plVar4 + 5);
      __3_YAXPEAX_Z(plVar4);
      plVar4 = plVar2;
    } while (*(char *)((longlong)plVar2 + 0x19) == '\0');
  }
  func_0x0001807464e2(0,0);
  pcVar3 = (code *)swi(3);
  (*pcVar3)();
  return;
}

