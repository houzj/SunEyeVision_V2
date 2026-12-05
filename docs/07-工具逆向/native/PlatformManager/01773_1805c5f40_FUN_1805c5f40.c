
undefined8 FUN_1805c5f40(undefined8 param_1,undefined8 param_2,longlong param_3)

{
  char cVar1;
  undefined8 uVar2;
  longlong lVar3;
  longlong lVar4;
  longlong lVar5;
  undefined8 in_stack_ffffffffffffffd8;
  undefined4 uVar7;
  undefined8 uVar6;
  
  uVar7 = (undefined4)((ulonglong)in_stack_ffffffffffffffd8 >> 0x20);
  if (param_3 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      FUN_18057a4b0(uVar2,4,&UNK_1807d22b8,&UNK_1807d22e8,CONCAT44(uVar7,0x493));
    }
    return 0xe0000001;
  }
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    uVar6 = CONCAT44(uVar7,0x496);
    FUN_18057a4b0(uVar2,2,&UNK_1807d2368,&UNK_1807d22e8,uVar6,param_3);
    uVar7 = (undefined4)((ulonglong)uVar6 >> 0x20);
  }
  lVar3 = FUN_180746068(0x68,0x180878bb9);
  lVar5 = 0;
  lVar4 = lVar5;
  if (lVar3 != 0) {
    lVar4 = FUN_1806ad600(lVar3);
  }
  if (lVar4 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      FUN_18057a4b0(uVar2,4,&UNK_1807d23f0,&UNK_1807d22e8,CONCAT44(uVar7,0x49f));
    }
  }
  else {
    FUN_1806ac560(param_2,lVar4);
    lVar4 = FUN_180746068(0x90,0x180878bb9);
    if (lVar4 != 0) {
      lVar5 = FUN_1806ac7e0(lVar4,&UNK_1807d23e4);
    }
    if (lVar5 != 0) {
      FUN_1806ac560(param_2,lVar5);
      uVar2 = FUN_1805c6600();
      if ((int)uVar2 != 0) {
        return uVar2;
      }
      uVar2 = FUN_1805d1120();
      if ((int)uVar2 != 0) {
        return uVar2;
      }
      uVar2 = FUN_1805c67f0();
      if ((int)uVar2 != 0) {
        return uVar2;
      }
      uVar2 = FUN_1805c69f0();
      if ((int)uVar2 != 0) {
        return uVar2;
      }
      uVar2 = FUN_1805c6ba0();
      if ((int)uVar2 != 0) {
        return uVar2;
      }
      uVar2 = FUN_1805c7ea0();
      if ((int)uVar2 != 0) {
        return uVar2;
      }
      uVar2 = FUN_1805c8fd0();
      if ((int)uVar2 != 0) {
        return uVar2;
      }
      uVar2 = FUN_1805ca970();
      if ((int)uVar2 != 0) {
        return uVar2;
      }
      uVar2 = FUN_1805cb0e0();
      if ((int)uVar2 != 0) {
        return uVar2;
      }
      uVar2 = FUN_1805d0310();
      if ((int)uVar2 != 0) {
        return uVar2;
      }
      uVar2 = FUN_1805d1390();
      if ((int)uVar2 != 0) {
        return uVar2;
      }
      uVar2 = FUN_1805d1e70();
      return uVar2;
    }
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      FUN_18057a4b0(uVar2,4,&UNK_1807d23b8,&UNK_1807d22e8,CONCAT44(uVar7,0x4a9));
      return 0xe0000003;
    }
  }
  return 0xe0000003;
}

