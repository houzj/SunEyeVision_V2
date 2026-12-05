
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

bool FUN_180182c70(longlong param_1,longlong param_2)

{
  int iVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined1 auStack_168 [32];
  undefined8 local_148;
  undefined1 local_140;
  undefined7 uStack_13f;
  undefined8 local_130;
  ulonglong local_128;
  undefined1 local_120;
  undefined7 uStack_11f;
  undefined8 local_110;
  ulonglong local_108;
  undefined1 local_f8 [224];
  ulonglong local_18;
  
  local_148 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_168;
  FUN_1801b5240(local_f8);
  FUN_18017cfd0(param_1,local_f8);
  if ((*(int *)(param_1 + 0x7c) == 2) && ((*(uint *)(param_2 + 0x10) >> 0xb & 1) != 0)) {
    uVar2 = FUN_180189e90();
    FUN_180193970(local_f8,uVar2);
  }
  uVar2 = FUN_1801a4840(param_2,&local_120);
  uVar3 = FUN_1801a4840(local_f8,&local_140);
  iVar1 = FUN_180020a60(uVar3,uVar2);
  if (0xf < local_128) {
    operator_delete((void *)CONCAT71(uStack_13f,local_140));
  }
  local_128 = 0xf;
  local_130 = 0;
  local_140 = 0;
  if (0xf < local_108) {
    operator_delete((void *)CONCAT71(uStack_11f,local_120));
  }
  local_108 = 0xf;
  local_110 = 0;
  local_120 = 0;
  FUN_1801b5680(local_f8);
  return iVar1 == 0;
}

