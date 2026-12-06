
undefined8 FUN_1805c69f0(undefined8 param_1,longlong param_2,longlong param_3)

{
  char cVar1;
  undefined8 uVar2;
  longlong lVar3;
  longlong lVar4;
  longlong lVar5;
  longlong lVar6;
  
  if (param_2 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      FUN_18057a4b0(uVar2,4,&UNK_1807d2720,&UNK_1807d25f8,0x5c4);
    }
    return 0xe0000001;
  }
  lVar3 = FUN_180746068(0x90,0x180878bb9);
  lVar5 = 0;
  lVar4 = lVar5;
  if (lVar3 != 0) {
    lVar4 = FUN_1806ac7e0(lVar3,&UNK_1807d1b80);
  }
  if (lVar4 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      FUN_18057a4b0(uVar2,4,&UNK_1807d26e8,&UNK_1807d25f8,0x5ca);
    }
  }
  else {
    FUN_1806ac560(param_2,lVar4);
    lVar3 = FUN_180746068(0x90,0x180878bb9);
    if (lVar3 != 0) {
      lVar5 = FUN_1806ac7e0(lVar3,&UNK_1807cb870);
    }
    if (lVar5 != 0) {
      lVar3 = FUN_1806adcb0(lVar5 + 0x50,&UNK_1807d1c40);
      if (lVar3 != 0) {
        lVar6 = -1;
        do {
          lVar6 = lVar6 + 1;
        } while (*(char *)(param_3 + lVar6) != '\0');
        FUN_1806aba90(lVar3 + 0x28,param_3);
      }
      FUN_1806ac560(lVar4,lVar5);
      return 0;
    }
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      FUN_18057a4b0(uVar2,4,&UNK_1807d26b8,&UNK_1807d25f8,0x5d2);
      return 0xe0000003;
    }
  }
  return 0xe0000003;
}

