
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801a9940(undefined8 *param_1)

{
  undefined *puVar1;
  undefined *puVar2;
  int iVar3;
  undefined8 uVar4;
  undefined1 auStack_78 [32];
  undefined1 local_58 [8];
  undefined8 local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  iVar3 = FUN_1801aea00();
  if (iVar3 != 5) {
    local_58[0] = 0;
    uVar4 = FUN_180193b80(local_48,3,"D:\\PB\\protobuf_3.0.0-beta-4\\src\\google/protobuf/map.h",
                          0x186);
    iVar3 = FUN_1801aea00(param_1);
    puVar2 = PTR_s_double_18020a148;
    puVar1 = (&PTR_s_ERROR_18020a120)[iVar3];
    uVar4 = FUN_180193d70(uVar4,"Protocol Buffer map usage error:\n");
    uVar4 = FUN_180193d70(uVar4,"MapValueRef::GetDoubleValue");
    uVar4 = FUN_180193d70(uVar4," type does not match\n");
    uVar4 = FUN_180193d70(uVar4,"  Expected : ");
    uVar4 = FUN_180193d70(uVar4,puVar2);
    uVar4 = FUN_180193d70(uVar4,&DAT_180229030);
    uVar4 = FUN_180193d70(uVar4,"  Actual   : ");
    uVar4 = FUN_180193d70(uVar4,puVar1);
    FUN_180193ca0(local_58,uVar4);
    FUN_180193c40(local_48);
  }
  return *(undefined8 *)*param_1;
}

