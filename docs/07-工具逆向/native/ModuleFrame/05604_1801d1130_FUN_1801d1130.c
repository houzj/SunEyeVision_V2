
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801d1130(longlong param_1,undefined8 param_2)

{
  undefined8 *puVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  char cVar4;
  uint uVar5;
  undefined8 uVar6;
  undefined8 *_Buf1;
  undefined8 *_Buf2;
  ulonglong _Size;
  undefined8 *puVar7;
  ulonglong uVar8;
  undefined1 auStack_a8 [32];
  undefined8 local_88;
  undefined8 local_80 [2];
  ulonglong local_70;
  ulonglong local_68;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
  local_88 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  cVar4 = FUN_1801d1350();
  if (cVar4 != '\0') {
    puVar1 = (undefined8 *)(param_1 + 0x30);
    while( true ) {
      local_68 = 0xf;
      local_70 = 0;
      local_80[0]._0_1_ = 0;
      FUN_180006300(local_80,&DAT_18021dc78,1);
      uVar8 = local_68;
      uVar3 = local_70;
      puVar7 = (undefined8 *)CONCAT71(local_80[0]._1_7_,(undefined1)local_80[0]);
      _Buf2 = local_80;
      if (0xf < local_68) {
        _Buf2 = puVar7;
      }
      uVar2 = *(ulonglong *)(param_1 + 0x40);
      _Buf1 = puVar1;
      if (0xf < *(ulonglong *)(param_1 + 0x48)) {
        _Buf1 = (undefined8 *)*puVar1;
      }
      _Size = local_70;
      if (uVar2 < local_70) {
        _Size = uVar2;
      }
      if (_Size == 0) {
        uVar5 = 0;
      }
      else {
        uVar5 = memcmp(_Buf1,_Buf2,_Size);
      }
      if (uVar5 == 0) {
        if (uVar2 < uVar3) {
          uVar5 = 0xffffffff;
        }
        else {
          uVar5 = (uint)(uVar2 != uVar3);
        }
      }
      if (uVar5 == 0) {
        FUN_1801d8080(param_1 + 0x28);
        puVar7 = (undefined8 *)CONCAT71(local_80[0]._1_7_,(undefined1)local_80[0]);
        uVar8 = local_68;
      }
      if (0xf < uVar8) {
        operator_delete(puVar7);
      }
      if (uVar5 != 0) {
        return 1;
      }
      local_68 = 0xf;
      local_70 = 0;
      local_80[0]._0_1_ = 0;
      if ((*(int *)(param_1 + 0x28) != 2) &&
         (((*(char *)(param_1 + 0xf7) == '\0' && (*(char *)(param_1 + 0xf5) == '\0')) ||
          (*(int *)(param_1 + 0x28) != 3)))) break;
      if (local_80 != puVar1) {
        FUN_180006470(local_80,puVar1,0,0xffffffffffffffff);
      }
      FUN_1801d8080(param_1 + 0x28);
      FUN_18001f5e0(param_2,&DAT_18021dc78,1);
      FUN_18001f7a0(param_2,local_80,0);
      if (0xf < local_68) {
        operator_delete((void *)CONCAT71(local_80[0]._1_7_,(undefined1)local_80[0]));
      }
    }
    uVar6 = FUN_18016e4c0(local_60,"Expected identifier, got: ",puVar1);
    FUN_1801d4640(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar6);
    if (0xf < local_48) {
      operator_delete(local_60[0]);
    }
    if (0xf < local_68) {
      operator_delete((void *)CONCAT71(local_80[0]._1_7_,(undefined1)local_80[0]));
    }
  }
  return 0;
}

