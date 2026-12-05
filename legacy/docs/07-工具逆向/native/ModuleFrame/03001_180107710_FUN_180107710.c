
undefined1 *
FUN_180107710(undefined1 *param_1,undefined4 param_2,undefined8 param_3,undefined8 param_4)

{
  char *pcVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  FUN_180006300(param_1,&DAT_18021cf35,0,param_4,0,0xfffffffffffffffe);
  switch(param_2) {
  case 1:
    uVar2 = 3;
    pcVar1 = "int";
    break;
  case 2:
    uVar2 = 5;
    pcVar1 = "float";
    break;
  case 3:
    uVar2 = 6;
    pcVar1 = "string";
    break;
  case 4:
    uVar2 = 5;
    pcVar1 = "image";
    break;
  case 5:
    uVar2 = 8;
    pcVar1 = "pointset";
    break;
  case 6:
    uVar2 = 9;
    pcVar1 = "bytearray";
    break;
  case 7:
    uVar2 = 6;
    pcVar1 = "double";
    break;
  default:
    uVar2 = 7;
    pcVar1 = "unknown";
  }
  FUN_180006300(param_1,pcVar1,uVar2,param_4,1,uVar3);
  return param_1;
}

