
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_1801d96a0(longlong param_1,longlong *param_2,int *param_3)

{
  ulonglong uVar1;
  longlong lVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  int *piVar5;
  ulonglong uVar6;
  int iVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined1 auStack_a8 [32];
  undefined1 local_88 [4];
  int local_84;
  int local_80 [2];
  undefined8 local_78;
  undefined1 local_70 [56];
  ulonglong local_38;
  
  local_78 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  local_84 = 0;
  if (*(longlong *)(param_1 + 8) == 0) {
    local_88[0] = 0;
    uVar3 = FUN_180193b80(local_70,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\io\\zero_copy_stream_impl_lite.cc"
                          ,0xa0);
    local_84 = 1;
    uVar3 = FUN_180193d70(uVar3,"CHECK failed: target_ != NULL: ");
    FUN_180193ca0(local_88,uVar3);
    FUN_180193c40(local_70);
  }
  puVar9 = *(undefined8 **)(param_1 + 8);
  uVar4 = puVar9[2];
  uVar6 = puVar9[3];
  iVar7 = (int)uVar4;
  if ((ulonglong)(longlong)iVar7 < uVar6) {
    uVar1 = uVar6;
    if (uVar6 <= uVar4) {
LAB_1801d97f2:
      puVar9[2] = uVar6;
      if (0xf < uVar1) {
        puVar9 = (undefined8 *)*puVar9;
      }
      *(undefined1 *)((longlong)puVar9 + uVar6) = 0;
      goto LAB_1801d9810;
    }
  }
  else {
    if (0x3fffffff < iVar7) {
      local_88[0] = 0;
      uVar3 = FUN_180193b80(local_70,2,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\io\\zero_copy_stream_impl_lite.cc"
                            ,0xad);
      uVar3 = FUN_180193d70(uVar3,"Cannot allocate buffer larger than kint32max for ");
      uVar3 = FUN_180193d70(uVar3,"StringOutputStream.");
      FUN_180193ca0(local_88,uVar3);
      uVar4 = FUN_180193c40(local_70);
      return uVar4 & 0xffffffffffffff00;
    }
    local_84 = 0x10;
    local_80[0] = iVar7 * 2;
    piVar5 = &local_84;
    if (0xf < iVar7 * 2) {
      piVar5 = local_80;
    }
    uVar6 = (ulonglong)*piVar5;
    if (uVar6 <= uVar4) {
      uVar1 = puVar9[3];
      goto LAB_1801d97f2;
    }
  }
  FUN_18003b480(puVar9,uVar6 - uVar4,0);
LAB_1801d9810:
  puVar9 = *(undefined8 **)(param_1 + 8);
  puVar8 = (undefined8 *)0x0;
  if ((puVar9[2] != 0) && (puVar8 = puVar9, 0xf < (ulonglong)puVar9[3])) {
    puVar8 = (undefined8 *)*puVar9;
  }
  *param_2 = (longlong)iVar7 + (longlong)puVar8;
  lVar2 = *(longlong *)(param_1 + 8);
  *param_3 = *(int *)(lVar2 + 0x10) - iVar7;
  return CONCAT71((int7)((ulonglong)lVar2 >> 8),1);
}

