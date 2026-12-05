
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801d1800(longlong param_1,longlong *param_2,longlong param_3)

{
  ulonglong uVar1;
  longlong lVar2;
  ulonglong uVar3;
  char cVar4;
  uint uVar5;
  undefined8 *_Buf1;
  undefined1 *_Buf2;
  ulonglong _Size;
  ulonglong uVar6;
  undefined1 *puVar7;
  bool bVar8;
  undefined1 auStack_98 [32];
  longlong local_78;
  longlong local_70;
  undefined8 local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  ulonglong local_50;
  ulonglong local_48;
  ulonglong local_40;
  
  local_68 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  local_48 = 0xf;
  local_50 = 0;
  local_60 = 0;
  local_70 = param_1;
  FUN_180006300(&local_60,&DAT_180204bc0,1);
  uVar6 = local_48;
  uVar3 = local_50;
  _Buf1 = (undefined8 *)(param_1 + 0x30);
  puVar7 = (undefined1 *)CONCAT71(uStack_5f,local_60);
  _Buf2 = &local_60;
  if (0xf < local_48) {
    _Buf2 = puVar7;
  }
  uVar1 = *(ulonglong *)(param_1 + 0x40);
  if (0xf < *(ulonglong *)(param_1 + 0x48)) {
    _Buf1 = (undefined8 *)*_Buf1;
  }
  _Size = local_50;
  if (uVar1 < local_50) {
    _Size = uVar1;
  }
  if (_Size == 0) {
    uVar5 = 0;
  }
  else {
    uVar5 = memcmp(_Buf1,_Buf2,_Size);
  }
  lVar2 = local_70;
  if (uVar5 == 0) {
    if (uVar1 < uVar3) {
      uVar5 = 0xffffffff;
    }
    else {
      uVar5 = (uint)(uVar1 != uVar3);
    }
  }
  bVar8 = uVar5 == 0;
  if (bVar8) {
    FUN_1801d8080(local_70 + 0x28);
    puVar7 = (undefined1 *)CONCAT71(uStack_5f,local_60);
    uVar6 = local_48;
  }
  if (0xf < uVar6) {
    operator_delete(puVar7);
  }
  if (bVar8) {
    param_3 = param_3 + 1;
  }
  cVar4 = FUN_1801d1c40(lVar2,&local_78,param_3);
  if (cVar4 != '\0') {
    if (bVar8) {
      if (local_78 == -0x8000000000000000) {
        *param_2 = -0x8000000000000000;
        return 1;
      }
      local_78 = -local_78;
    }
    *param_2 = local_78;
    return 1;
  }
  return 0;
}

