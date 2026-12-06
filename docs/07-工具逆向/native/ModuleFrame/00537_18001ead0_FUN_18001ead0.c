
undefined1 * FUN_18001ead0(undefined8 param_1,undefined1 *param_2,int param_3,undefined8 param_4)

{
  char *pcVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  *(undefined8 *)(param_2 + 0x18) = 0xf;
  *(undefined8 *)(param_2 + 0x10) = 0;
  *param_2 = 0;
  FUN_180006300(param_2,&DAT_18021cf35,0,param_4,0,0xfffffffffffffffe);
  if (param_3 == 0) {
    uVar2 = 2;
    pcVar1 = "Ok";
  }
  else if (param_3 == 1) {
    uVar2 = 0xe;
    pcVar1 = "Exception pass";
  }
  else if (param_3 == 2) {
    uVar2 = 0xb;
    pcVar1 = "Branch pass";
  }
  else if (param_3 == 5) {
    uVar2 = 10;
    pcVar1 = "Loop break";
  }
  else if (param_3 == 6) {
    uVar2 = 0xd;
    pcVar1 = "loadfail pass";
  }
  else {
    uVar2 = 5;
    pcVar1 = "Error";
  }
  FUN_180006300(param_2,pcVar1,uVar2,param_4,1,uVar3);
  return param_2;
}

