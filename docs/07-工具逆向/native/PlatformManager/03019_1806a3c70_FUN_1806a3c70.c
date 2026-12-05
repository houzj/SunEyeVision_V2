
undefined8
FUN_1806a3c70(longlong param_1,undefined8 param_2,undefined4 param_3,longlong param_4,char param_5)

{
  longlong lVar1;
  longlong lVar2;
  char cVar3;
  undefined8 uVar4;
  undefined8 in_stack_ffffffffffffffd8;
  undefined4 uVar6;
  undefined8 uVar5;
  
  uVar6 = (undefined4)((ulonglong)in_stack_ffffffffffffffd8 >> 0x20);
  cVar3 = FUN_18057a5b0(1);
  if (cVar3 != '\0') {
    uVar4 = FUN_18057a310();
    uVar5 = CONCAT44(uVar6,0xfb);
    FUN_18057a4b0(uVar4,1,&UNK_1807eb528,&UNK_1807eb500,uVar5,*(undefined4 *)(param_1 + 0x1a0));
    uVar6 = (undefined4)((ulonglong)uVar5 >> 0x20);
  }
  lVar1 = param_1 + 0x238;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  lVar2 = *(longlong *)(param_1 + 0x230);
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  if (lVar2 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,4,&UNK_1807eb498,&UNK_1807eb500,CONCAT44(uVar6,0xfe));
    }
    uVar4 = 0xe0000312;
  }
  else if (param_4 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,4,&UNK_1807eb4d0,&UNK_1807eb500,CONCAT44(uVar6,0x104));
    }
    uVar4 = 0xe0000001;
  }
  else if (param_5 == '\0') {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,4,&UNK_1807eb580,&UNK_1807eb500,CONCAT44(uVar6,0x10a));
    }
    uVar4 = 0xe0000718;
  }
  else {
    uVar4 = FUN_1805d32d0();
    uVar4 = FUN_1805e31a0(uVar4,*(undefined4 *)(param_1 + 0x1a0),param_2,param_3,param_4);
  }
  return uVar4;
}

