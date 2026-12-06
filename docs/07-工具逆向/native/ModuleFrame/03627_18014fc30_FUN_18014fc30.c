
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 * FUN_18014fc30(undefined8 *param_1,undefined8 *param_2,int *param_3)

{
  undefined8 *puVar1;
  undefined1 auStack_88 [32];
  undefined8 local_68;
  undefined8 uStack_60;
  undefined2 local_58;
  undefined8 local_48;
  undefined8 uStack_40;
  undefined4 local_38;
  undefined8 local_30;
  ulonglong local_28;
  
  local_30 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  switch(param_3[4] + -2) {
  case 0:
    FUN_18014dbc0(param_2,param_1,*param_3);
    break;
  case 1:
    FUN_18014c550(param_2,param_1,*param_3);
    break;
  case 2:
    if (param_2[2] == 0) {
      FUN_18014d900(param_2,*(undefined8 *)param_3);
    }
    else {
      FUN_18014d870();
    }
    goto LAB_18014fcc3;
  case 3:
    if (param_2[2] == 0) {
      FUN_18014d9d0(param_2,*(undefined8 *)param_3);
      *param_1 = *param_2;
      return param_1;
    }
    FUN_18014fa40();
LAB_18014fcc3:
    *param_1 = *param_2;
    break;
  case 4:
    if ((param_2[2] == 0) || (*(char *)(param_2[2] + 0x11) == '\0')) {
      FUN_18014de00(param_2,CONCAT71((int7)(int3)((uint)(param_3[4] + -2) >> 8),*param_3 != 0));
      *param_1 = *param_2;
    }
    else {
      FUN_18014dbc0(param_2,param_1,*param_3 != 0);
    }
    break;
  case 5:
    FUN_18014e310(param_2,param_1,(short)*param_3);
    break;
  case 6:
    puVar1 = (undefined8 *)param_2[2];
    if (puVar1 == (undefined8 *)0x0) {
      local_68 = CONCAT26(local_68._6_2_,0x2000000000);
      uStack_60 = 0xffffffff00000000;
      local_58 = 0;
      puVar1 = &local_68;
    }
    else {
      local_48 = *puVar1;
      uStack_40 = puVar1[1];
      local_38 = *(undefined4 *)(puVar1 + 2);
      puVar1 = &local_48;
    }
    FUN_18014e460(param_2,*(undefined8 *)param_3,puVar1);
    *param_1 = *param_2;
    break;
  case 7:
    puVar1 = (undefined8 *)param_2[2];
    if (puVar1 == (undefined8 *)0x0) {
      local_68 = CONCAT26(local_68._6_2_,0x2000000000);
      uStack_60 = 0xffffffff00000000;
      local_58 = 0;
      puVar1 = &local_68;
    }
    else {
      local_48 = *puVar1;
      uStack_40 = puVar1[1];
      local_38 = *(undefined4 *)(puVar1 + 2);
      puVar1 = &local_48;
    }
    FUN_18014eaa0(param_2,*(undefined8 *)param_3,puVar1);
    *param_1 = *param_2;
    break;
  case 8:
    FUN_18014ee00(param_2,param_1,*(undefined8 *)param_3);
    break;
  case 9:
    local_68 = *(undefined8 *)param_3;
    uStack_60 = *(undefined8 *)(param_3 + 2);
    FUN_18014f0a0(param_2,param_1,&local_68);
    break;
  case 10:
    FUN_18014fb60(param_2,param_1,*(undefined8 *)param_3);
    break;
  case 0xb:
    (**(code **)(param_3 + 2))(*(undefined8 *)param_3,param_2[3]);
    *param_1 = *param_2;
    break;
  default:
    *param_1 = *param_2;
  }
  return param_1;
}

