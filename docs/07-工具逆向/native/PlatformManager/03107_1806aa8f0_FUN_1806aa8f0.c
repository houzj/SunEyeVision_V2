
undefined8
FUN_1806aa8f0(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  longlong lVar2;
  undefined8 uVar3;
  
  lVar2 = FUN_1806aa860(param_1,param_3,param_4);
  if (lVar2 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      FUN_18057a4b0(uVar3,4,&UNK_1807ec2a8,&UNK_1807ec288,0xdf);
    }
    return 0xe0000018;
  }
  func_0x000180746604(lVar2,param_2,param_3);
  UnmapViewOfFile(lVar2);
  return 0;
}

