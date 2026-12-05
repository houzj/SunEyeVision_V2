
void FUN_180759528(undefined8 param_1,longlong param_2)

{
  longlong lVar1;
  undefined8 uVar2;
  code *pcVar3;
  longlong lVar4;
  
  lVar4 = *(longlong *)(param_2 + 0x60);
  lVar1 = *(longlong *)(param_2 + 0x70);
  if (lVar4 != lVar1) {
    uVar2 = *(undefined8 *)(param_2 + 0x78);
    do {
      FUN_1806c6d00(uVar2,lVar4);
      lVar4 = lVar4 + 0x50;
    } while (lVar4 != lVar1);
  }
  func_0x0001807464e2(0,0);
  pcVar3 = (code *)swi(3);
  (*pcVar3)();
  return;
}

