
void FUN_180753780(undefined8 param_1,longlong param_2)

{
  longlong lVar1;
  code *pcVar2;
  
  lVar1 = *(longlong *)(param_2 + 0x40);
  ___V_YAXPEAX_Z(*(undefined8 *)(lVar1 + 0x10));
  ___V_YAXPEAX_Z(*(undefined8 *)(lVar1 + 0x20));
  ___V_YAXPEAX_Z(*(undefined8 *)(lVar1 + 0x28));
  func_0x0001807464e2(0,0);
  pcVar2 = (code *)swi(3);
  (*pcVar2)();
  return;
}

