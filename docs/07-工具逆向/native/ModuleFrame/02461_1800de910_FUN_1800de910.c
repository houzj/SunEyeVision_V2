
undefined1 * FUN_1800de910(undefined8 param_1,undefined1 *param_2,int param_3,undefined8 param_4)

{
  char *pcVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  *(undefined8 *)(param_2 + 0x18) = 0xf;
  *(undefined8 *)(param_2 + 0x10) = 0;
  *param_2 = 0;
  FUN_180006300(param_2,&DAT_18021cf35,0,param_4,0,0xfffffffffffffffe);
  if (param_3 == 1) {
    pcVar1 = "free";
  }
  else {
    if (param_3 != 2) {
      uVar2 = 7;
      if (param_3 == 3) {
        pcVar1 = "stopped";
      }
      else {
        pcVar1 = "unknown";
      }
      goto LAB_1800de999;
    }
    pcVar1 = "busy";
  }
  uVar2 = 4;
LAB_1800de999:
  FUN_180006300(param_2,pcVar1,uVar2,param_4,1,uVar3);
  return param_2;
}

