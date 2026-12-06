
void FUN_18074ca50(undefined8 param_1,longlong param_2)

{
  longlong lVar1;
  code *pcVar2;
  
  lVar1 = *(longlong *)(param_2 + 0x70);
  FUN_1805a4e40(lVar1 + 0x28);
  __3_YAXPEAX_Z(lVar1);
  func_0x0001807464e2(0,0);
  pcVar2 = (code *)swi(3);
  (*pcVar2)();
  return;
}

