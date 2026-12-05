
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805850d0(undefined8 *param_1,undefined8 *param_2,int *param_3)

{
  undefined8 *puVar1;
  undefined1 auStack_88 [32];
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined2 uStack_58;
  undefined8 uStack_48;
  undefined8 uStack_40;
  undefined4 uStack_38;
  undefined8 uStack_30;
  ulonglong uStack_28;
  
  uStack_30 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  switch(param_3[4] + -2) {
  case 0:
    FUN_180585f90(param_2,param_1,*param_3);
    break;
  case 1:
    FUN_180585fe0(param_2,param_1,*param_3);
    break;
  case 2:
    if (param_2[2] == 0) {
      FUN_1805872c0(param_2,*(undefined8 *)param_3);
    }
    else {
      FUN_180586870();
    }
    goto code_r0x000180585163;
  case 3:
    if (param_2[2] == 0) {
      FUN_180587420(param_2,*(undefined8 *)param_3);
      *param_1 = *param_2;
      break;
    }
    FUN_1805866b0();
code_r0x000180585163:
    *param_1 = *param_2;
    break;
  case 4:
    if ((param_2[2] == 0) || (*(char *)(param_2[2] + 0x11) == '\0')) {
      FUN_180586720(param_2,CONCAT71((int7)(int3)((uint)(param_3[4] + -2) >> 8),*param_3 != 0));
      *param_1 = *param_2;
    }
    else {
      FUN_180585f90(param_2,param_1,*param_3 != 0);
    }
    break;
  case 5:
    FUN_180586090(param_2,param_1,(char)*param_3);
    break;
  case 6:
    puVar1 = (undefined8 *)param_2[2];
    if (puVar1 == (undefined8 *)0x0) {
      uStack_68 = CONCAT26(uStack_68._6_2_,0x2000000000);
      uStack_60 = 0xffffffff00000000;
      uStack_58 = 0;
      puVar1 = &uStack_68;
    }
    else {
      uStack_48 = *puVar1;
      uStack_40 = puVar1[1];
      uStack_38 = *(undefined4 *)(puVar1 + 2);
      puVar1 = &uStack_48;
    }
    FUN_180586990(param_2,*(undefined8 *)param_3,puVar1);
    *param_1 = *param_2;
    break;
  case 7:
    puVar1 = (undefined8 *)param_2[2];
    if (puVar1 == (undefined8 *)0x0) {
      uStack_68 = CONCAT26(uStack_68._6_2_,0x2000000000);
      uStack_60 = 0xffffffff00000000;
      uStack_58 = 0;
      puVar1 = &uStack_68;
    }
    else {
      uStack_48 = *puVar1;
      uStack_40 = puVar1[1];
      uStack_38 = *(undefined4 *)(puVar1 + 2);
      puVar1 = &uStack_48;
    }
    FUN_180586bc0(param_2,*(undefined8 *)param_3,puVar1);
    *param_1 = *param_2;
    break;
  case 8:
    FUN_1805855d0(param_2,param_1,*(undefined8 *)param_3);
    break;
  case 9:
    uStack_68 = *(undefined8 *)param_3;
    uStack_60 = *(undefined8 *)(param_3 + 2);
    FUN_1805856c0(param_2,param_1,&uStack_68);
    break;
  case 10:
    FUN_180585820(param_2,param_1,*(undefined8 *)param_3);
    break;
  case 0xb:
    (**(code **)(param_3 + 2))(*(undefined8 *)param_3,param_2[3]);
    *param_1 = *param_2;
    break;
  default:
    *param_1 = *param_2;
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_88);
  return;
}

