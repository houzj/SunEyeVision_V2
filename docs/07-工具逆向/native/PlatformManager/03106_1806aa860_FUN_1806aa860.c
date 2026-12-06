
longlong FUN_1806aa860(longlong param_1,undefined8 param_2,undefined4 param_3)

{
  char cVar1;
  undefined4 uVar2;
  longlong lVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  undefined4 uVar6;
  
  lVar3 = MapViewOfFile(*(undefined8 *)(param_1 + 8),0xf001f,0,param_3,param_2);
  uVar6 = (undefined4)((ulonglong)param_2 >> 0x20);
  if (lVar3 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      puVar5 = (undefined8 *)(param_1 + 0x10);
      if (0xf < *(ulonglong *)(param_1 + 0x28)) {
        puVar5 = (undefined8 *)*puVar5;
      }
      uVar2 = GetLastError();
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,4,&UNK_1807ec2e0,&UNK_1807ec2c0,CONCAT44(uVar6,0xbb),puVar5,uVar2);
    }
    lVar3 = 0;
  }
  return lVar3;
}

