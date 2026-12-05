
undefined1 *
FUN_18008bd00(undefined8 param_1,undefined1 *param_2,undefined4 param_3,undefined8 param_4)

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
  case 1:
    uVar2 = 5;
    pcVar1 = "image";
    break;
  case 2:
    uVar2 = 3;
    pcVar1 = "box";
    break;
  case 3:
    uVar2 = 7;
    pcVar1 = "annulus";
    break;
  case 4:
    uVar2 = 7;
    pcVar1 = "polygon";
    break;
  case 5:
    uVar2 = 0xb;
    pcVar1 = "linecaliper";
    break;
  case 6:
    uVar2 = 0xd;
    pcVar1 = "circlecaliper";
    break;
  default:
    goto switchD_18008bd72_caseD_7;
  case 10:
    uVar2 = 0xd;
    pcVar1 = "sectorcaliper";
    break;
  case 0xb:
    uVar2 = 0xc;
    pcVar1 = "matrixcircle";
    break;
  case 0x80:
    uVar2 = 8;
    pcVar1 = "multiple";
  }
  FUN_180006300(param_2,pcVar1,uVar2,param_4,1,uVar3);
switchD_18008bd72_caseD_7:
  return param_2;
}

