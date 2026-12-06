
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801ce6e0(longlong param_1,undefined8 param_2)

{
  int iVar1;
  undefined8 uVar2;
  undefined1 auStack_b8 [32];
  undefined8 local_98;
  undefined1 local_90;
  undefined7 uStack_8f;
  undefined8 local_80;
  ulonglong local_78;
  undefined1 local_70;
  undefined7 uStack_6f;
  undefined8 local_60;
  ulonglong local_58;
  undefined1 local_50;
  undefined7 uStack_4f;
  undefined8 local_40;
  ulonglong local_38;
  void *local_30 [3];
  ulonglong local_18;
  ulonglong local_10;
  
  local_98 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  iVar1 = FUN_180020a60(param_1 + 0x30);
  if (iVar1 == 0) {
    FUN_1801d8080(param_1 + 0x28);
    uVar2 = 1;
  }
  else {
    uVar2 = FUN_18016e4c0(local_30,"Expected \"",param_2);
    uVar2 = FUN_18001f730(&local_70,uVar2,"\", found \"");
    uVar2 = FUN_18016e480(&local_90,uVar2,param_1 + 0x30);
    uVar2 = FUN_18001f730(&local_50,uVar2,&DAT_18020ce60);
    FUN_1801d4640(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar2);
    if (0xf < local_38) {
      operator_delete((void *)CONCAT71(uStack_4f,local_50));
    }
    local_38 = 0xf;
    local_40 = 0;
    local_50 = 0;
    if (0xf < local_78) {
      operator_delete((void *)CONCAT71(uStack_8f,local_90));
    }
    local_78 = 0xf;
    local_80 = 0;
    local_90 = 0;
    if (0xf < local_58) {
      operator_delete((void *)CONCAT71(uStack_6f,local_70));
    }
    local_58 = 0xf;
    local_60 = 0;
    local_70 = 0;
    if (0xf < local_18) {
      operator_delete(local_30[0]);
    }
    uVar2 = 0;
  }
  return uVar2;
}

