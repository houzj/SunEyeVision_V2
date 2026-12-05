
undefined1 *
FUN_1800a71d0(undefined8 param_1,undefined1 *param_2,undefined4 param_3,undefined8 param_4)

{
  char *pcVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  *(undefined8 *)(param_2 + 0x18) = 0xf;
  *(undefined8 *)(param_2 + 0x10) = 0;
  *param_2 = 0;
  FUN_180006300(param_2,&DAT_18021cf35,0,param_4,0,0xfffffffffffffffe);
  switch(param_3) {
  case 0:
    uVar2 = 7;
    pcVar1 = "invalid";
    break;
  case 1:
    uVar2 = 0xc;
    pcVar1 = "greater than";
    break;
  case 2:
    uVar2 = 9;
    pcVar1 = "less than";
    break;
  case 3:
    uVar2 = 8;
    pcVar1 = "equal to";
    break;
  case 4:
    uVar2 = 9;
    pcVar1 = "not equal";
    break;
  case 5:
    uVar2 = 0x18;
    pcVar1 = "greater than or equal to";
    break;
  case 6:
    uVar2 = 0x15;
    pcVar1 = "less than or equal to";
    break;
  default:
    goto switchD_1800a7236_default;
  }
  FUN_180006300(param_2,pcVar1,uVar2,param_4,1,uVar3);
switchD_1800a7236_default:
  return param_2;
}

