
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18064b0f0(undefined8 *param_1,undefined8 *param_2,int *param_3)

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
    FUN_18064bee0(param_2,param_1,*param_3);
    break;
  case 1:
    FUN_18064bf30(param_2,param_1,*param_3);
    break;
  case 2:
    if (param_2[2] == 0) {
      FUN_18064d2e0(param_2,*(undefined8 *)param_3);
    }
    else {
      FUN_18064c930();
    }
    goto code_r0x00018064b183;
  case 3:
    if (param_2[2] == 0) {
      FUN_18064d440(param_2,*(undefined8 *)param_3);
      *param_1 = *param_2;
      break;
    }
    FUN_18064c600();
code_r0x00018064b183:
    *param_1 = *param_2;
    break;
  case 4:
    if ((param_2[2] == 0) || (*(char *)(param_2[2] + 0x11) == '\0')) {
      FUN_18064c770(param_2,CONCAT71((int7)(int3)((uint)(param_3[4] + -2) >> 8),*param_3 != 0));
      *param_1 = *param_2;
    }
    else {
      FUN_18064bee0(param_2,param_1,*param_3 != 0);
    }
    break;
  case 5:
    FUN_18064bfe0(param_2,param_1,(short)*param_3);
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
    FUN_18064ca40(param_2,*(undefined8 *)param_3,puVar1);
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
    FUN_18064cc70(param_2,*(undefined8 *)param_3,puVar1);
    *param_1 = *param_2;
    break;
  case 8:
    FUN_18064b680(param_2,param_1,*(undefined8 *)param_3);
    break;
  case 9:
    uStack_68 = *(undefined8 *)param_3;
    uStack_60 = *(undefined8 *)(param_3 + 2);
    FUN_18064b770(param_2,param_1,&uStack_68);
    break;
  case 10:
    FUN_18064b8d0(param_2,param_1,*(undefined8 *)param_3);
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

