
void FUN_1807587d0(undefined8 param_1,longlong param_2)

{
  longlong lVar1;
  code *pcVar2;
  
  lVar1 = *(longlong *)(param_2 + 0x80);
  FUN_1806b95c0(lVar1 + 0x20);
  __3_YAXPEAX_Z(lVar1);
  func_0x0001807464e2(0,0);
  pcVar2 = (code *)swi(3);
  (*pcVar2)();
  return;
}

