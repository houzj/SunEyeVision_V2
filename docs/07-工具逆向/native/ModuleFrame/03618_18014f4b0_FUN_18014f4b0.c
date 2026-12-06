
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18014f4b0(ulonglong param_1,_Locinfo *param_2)

{
  undefined1 *puVar1;
  char *pcVar2;
  undefined8 uVar3;
  undefined1 auStackY_c8 [32];
  char local_98 [8];
  wchar_t local_90 [4];
  ulonglong local_88 [2];
  _Cvtvec local_78;
  _Cvtvec local_48;
  ulonglong local_18;
  
  local_88[1] = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStackY_c8;
  local_88[0] = param_1;
  std::_Locinfo::_Getlconv(param_2);
  std::_Locinfo::_Getcvt(param_2,&local_78);
  *(undefined8 *)(param_1 + 0x10) = 0;
  *(undefined8 *)(param_1 + 0x20) = 0;
  *(undefined8 *)(param_1 + 0x28) = 0;
  std::_Locinfo::_Getcvt(param_2,&local_48);
  puVar1 = operator_new(1);
  *puVar1 = 0;
  *(undefined1 **)(param_1 + 0x10) = puVar1;
  pcVar2 = std::_Locinfo::_Getfalse(param_2);
  uVar3 = FUN_18014f3b0(pcVar2);
  *(undefined8 *)(param_1 + 0x20) = uVar3;
  pcVar2 = std::_Locinfo::_Gettrue(param_2);
  uVar3 = FUN_18014f3b0(pcVar2);
  *(undefined8 *)(param_1 + 0x28) = uVar3;
  local_98[0] = '.';
  local_90[0] = L'\0';
  local_88[0] = local_88[0] & 0xffffffff00000000;
  _Mbrtowc(local_90,local_98,1,(mbstate_t *)local_88,&local_78);
  *(wchar_t *)(param_1 + 0x18) = local_90[0];
  local_98[0] = ',';
  local_90[0] = L'\0';
  local_88[0] = local_88[0] & 0xffffffff00000000;
  _Mbrtowc(local_90,local_98,1,(mbstate_t *)local_88,&local_78);
  *(wchar_t *)(param_1 + 0x1a) = local_90[0];
  return;
}

