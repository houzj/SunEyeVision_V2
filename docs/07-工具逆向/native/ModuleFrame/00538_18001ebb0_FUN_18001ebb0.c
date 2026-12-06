
undefined1 * FUN_18001ebb0(undefined8 param_1,undefined1 *param_2,int param_3,undefined8 param_4)

{
  char *pcVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  *(undefined8 *)(param_2 + 0x18) = 0xf;
  *(undefined8 *)(param_2 + 0x10) = 0;
  *param_2 = 0;
  FUN_180006300(param_2,&DAT_18021d2dc,4,param_4,0,0xfffffffffffffffe);
  if (param_3 == 1) {
    uVar2 = 6;
    pcVar1 = "normal";
  }
  else if (param_3 == 2) {
    uVar2 = 0x10;
    pcVar1 = "exception ignore";
  }
  else {
    if (param_3 != 4) {
      return param_2;
    }
    uVar2 = 0xd;
    pcVar1 = "branch ignore";
  }
  FUN_180006300(param_2,pcVar1,uVar2,param_4,1,uVar3);
  return param_2;
}

