
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801aad10(undefined8 param_1,undefined8 *param_2)

{
  undefined4 *puVar1;
  undefined4 *puVar2;
  undefined8 uVar3;
  undefined1 auStack_78 [32];
  undefined1 local_58 [4];
  undefined4 local_54;
  undefined8 local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  puVar2 = (undefined4 *)0x0;
  local_54 = 0;
  puVar1 = operator_new(0x30);
  if (puVar1 != (undefined4 *)0x0) {
    *puVar1 = 0;
    *(undefined8 *)(puVar1 + 2) = 0;
    *(undefined8 *)(puVar1 + 8) = 0;
    *(undefined8 *)(puVar1 + 10) = 0;
    puVar2 = puVar1;
  }
  *param_2 = puVar2;
  if (puVar2 == (undefined4 *)0x0) {
    local_58[0] = 0;
    uVar3 = FUN_180193b80(local_48,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google/protobuf/map_field_inl.h",0x8c
                         );
    local_54 = 1;
    uVar3 = FUN_180193d70(uVar3,"CHECK failed: map_iter->iter_ != NULL: ");
    FUN_180193ca0(local_58,uVar3);
    FUN_180193c40(local_48);
  }
  return;
}

