
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18001c5e0(longlong param_1,_Locinfo *param_2)

{
  char *pcVar1;
  undefined1 *puVar2;
  char *pcVar3;
  char *pcVar4;
  longlong lVar5;
  longlong lVar6;
  __uint64 _Var7;
  undefined1 auStack_b8 [32];
  longlong local_98;
  undefined8 local_90;
  _Cvtvec local_88;
  _Cvtvec local_58;
  ulonglong local_28;
  
  local_90 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  local_98 = param_1;
  std::_Locinfo::_Getlconv(param_2);
  std::_Locinfo::_Getcvt(param_2,&local_88);
  *(undefined8 *)(param_1 + 0x10) = 0;
  *(undefined8 *)(param_1 + 0x20) = 0;
  *(undefined8 *)(param_1 + 0x28) = 0;
  std::_Locinfo::_Getcvt(param_2,&local_58);
  puVar2 = operator_new(1);
  *puVar2 = 0;
  *(undefined1 **)(param_1 + 0x10) = puVar2;
  pcVar3 = std::_Locinfo::_Getfalse(param_2);
  lVar6 = -1;
  do {
    lVar5 = lVar6;
    lVar6 = lVar5 + 1;
  } while (pcVar3[lVar6] != '\0');
  _Var7 = lVar5 + 2;
  pcVar4 = operator_new(_Var7);
  pcVar1 = pcVar4;
  for (; _Var7 != 0; _Var7 = _Var7 - 1) {
    *pcVar1 = *pcVar3;
    pcVar1 = pcVar1 + 1;
    pcVar3 = pcVar3 + 1;
  }
  *(char **)(param_1 + 0x20) = pcVar4;
  pcVar3 = std::_Locinfo::_Gettrue(param_2);
  lVar6 = -1;
  do {
    lVar5 = lVar6;
    lVar6 = lVar5 + 1;
  } while (pcVar3[lVar6] != '\0');
  _Var7 = lVar5 + 2;
  pcVar4 = operator_new(_Var7);
  pcVar1 = pcVar4;
  for (; _Var7 != 0; _Var7 = _Var7 - 1) {
    *pcVar1 = *pcVar3;
    pcVar1 = pcVar1 + 1;
    pcVar3 = pcVar3 + 1;
  }
  *(char **)(param_1 + 0x28) = pcVar4;
  *(undefined2 *)(param_1 + 0x18) = 0x2c2e;
  return;
}

