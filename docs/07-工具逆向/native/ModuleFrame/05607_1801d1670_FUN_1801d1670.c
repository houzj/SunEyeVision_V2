
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801d1670(longlong param_1,undefined8 param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  char cVar3;
  uint uVar4;
  undefined8 *_Buf1;
  undefined1 *_Buf2;
  undefined *puVar5;
  undefined1 *puVar6;
  ulonglong uVar7;
  ulonglong _Size;
  undefined1 auStack_78 [32];
  undefined8 local_58;
  undefined1 local_50;
  undefined7 uStack_4f;
  ulonglong local_40;
  ulonglong local_38;
  ulonglong local_30;
  
  local_58 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  local_38 = 0xf;
  local_40 = 0;
  local_50 = 0;
  FUN_180006300(&local_50,&DAT_18022fb78,1);
  uVar7 = local_38;
  uVar2 = local_40;
  _Buf1 = (undefined8 *)(param_1 + 0x30);
  puVar6 = (undefined1 *)CONCAT71(uStack_4f,local_50);
  _Buf2 = &local_50;
  if (0xf < local_38) {
    _Buf2 = puVar6;
  }
  uVar1 = *(ulonglong *)(param_1 + 0x40);
  if (0xf < *(ulonglong *)(param_1 + 0x48)) {
    _Buf1 = (undefined8 *)*_Buf1;
  }
  _Size = local_40;
  if (uVar1 < local_40) {
    _Size = uVar1;
  }
  if (_Size == 0) {
    uVar4 = 0;
  }
  else {
    uVar4 = memcmp(_Buf1,_Buf2,_Size);
  }
  if (uVar4 == 0) {
    if (uVar1 < uVar2) {
      uVar4 = 0xffffffff;
    }
    else {
      uVar4 = (uint)(uVar1 != uVar2);
    }
  }
  if (uVar4 == 0) {
    FUN_1801d8080(param_1 + 0x28);
    puVar6 = (undefined1 *)CONCAT71(uStack_4f,local_50);
    uVar7 = local_38;
  }
  if (0xf < uVar7) {
    operator_delete(puVar6);
  }
  if (uVar4 != 0) {
    local_38 = 0xf;
    local_40 = 0;
    local_50 = 0;
    FUN_180006300(&local_50,&DAT_180217868,1);
    cVar3 = FUN_1801ce6e0(param_1,&local_50);
    if (0xf < local_38) {
      operator_delete((void *)CONCAT71(uStack_4f,local_50));
    }
    if (cVar3 == '\0') {
      return 0;
    }
    puVar5 = &DAT_18020ca8c;
  }
  else {
    puVar5 = &DAT_18022fbac;
  }
  FUN_180006300(param_2,puVar5,1);
  return 1;
}

