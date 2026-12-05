
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1 * FUN_18008fa00(undefined1 *param_1)

{
  longlong lVar1;
  longlong lVar2;
  undefined1 auStack_138 [32];
  uint local_118;
  uint local_110;
  uint local_108;
  uint local_100;
  uint local_f8;
  uint local_f0;
  uint local_e8;
  uint local_e0;
  uint local_d8;
  uint local_d0;
  undefined4 local_c8;
  GUID local_c0;
  char local_a8 [128];
  ulonglong local_28;
  longlong lVar3;
  
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_138;
  lVar2 = 0;
  local_c8 = 0;
  local_a8[0] = '\0';
  memset(local_a8 + 1,0,0x7f);
  CoCreateGuid(&local_c0);
  local_d0 = (uint)local_c0.Data4[7];
  local_d8 = (uint)local_c0.Data4[6];
  local_e0 = (uint)local_c0.Data4[5];
  local_e8 = (uint)local_c0.Data4[4];
  local_f0 = (uint)local_c0.Data4[3];
  local_f8 = (uint)local_c0.Data4[2];
  local_100 = (uint)local_c0.Data4[1];
  local_108 = (uint)local_c0.Data4[0];
  local_110 = (uint)local_c0.Data3;
  local_118 = (uint)local_c0.Data2;
  sprintf_s(local_a8,0x80,"{%08X-%04X-%04X-%02X%02X-%02X%02X%02X%02X%02X%02X}");
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  if (local_a8[0] != '\0') {
    lVar3 = -1;
    do {
      lVar2 = lVar3 + 1;
      lVar1 = lVar3 + 1;
      lVar3 = lVar2;
    } while (local_a8[lVar1] != '\0');
  }
  FUN_180006300(param_1,local_a8,lVar2);
  return param_1;
}

