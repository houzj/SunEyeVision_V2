
undefined8 FUN_1806aa990(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  undefined4 uVar2;
  longlong lVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  
  lVar3 = FUN_1806aa860(param_1,param_3,param_4);
  if (lVar3 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      puVar5 = (undefined8 *)(param_1 + 0x10);
      if (0xf < *(ulonglong *)(param_1 + 0x28)) {
        puVar5 = (undefined8 *)*puVar5;
      }
      uVar2 = GetLastError();
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,4,&UNK_1807ec2e0,&UNK_1807ec248,0xf4,puVar5,uVar2);
    }
    uVar4 = 0xe0000018;
  }
  else {
    func_0x000180746604(param_2,lVar3,param_3);
    UnmapViewOfFile(lVar3);
    uVar4 = 0;
  }
  return uVar4;
}

