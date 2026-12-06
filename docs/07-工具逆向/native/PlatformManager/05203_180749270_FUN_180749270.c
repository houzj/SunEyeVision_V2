
void FUN_180749270(void)

{
  code *pcVar1;
  longlong lVar2;
  
  FUN_1805a3ac0();
  lVar2 = 0;
  func_0x0001807464e2(0);
  lVar2 = *(longlong *)(lVar2 + 0x70);
  FUN_18059dc80(lVar2 + 0x28);
  __3_YAXPEAX_Z(lVar2);
  func_0x0001807464e2(0,0);
  pcVar1 = (code *)swi(3);
  (*pcVar1)();
  return;
}

