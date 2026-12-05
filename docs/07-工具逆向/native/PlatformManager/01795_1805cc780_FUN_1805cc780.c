
undefined8 FUN_1805cc780(undefined8 param_1,longlong param_2,undefined4 *param_3)

{
  char cVar1;
  undefined8 uVar2;
  longlong lVar3;
  longlong lVar4;
  longlong lVar5;
  undefined8 *puVar6;
  longlong lVar7;
  
  if (param_2 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      FUN_18057a4b0(uVar2,4,&UNK_1807d3410,&UNK_1807d3870,0xbcc);
    }
    return 0xe0000001;
  }
  lVar3 = FUN_180746068(0x90,0x180878bb9);
  lVar5 = 0;
  lVar4 = lVar5;
  if (lVar3 != 0) {
    lVar4 = FUN_1806ac7e0(lVar3,&UNK_1807d3858);
  }
  if (lVar4 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      FUN_18057a4b0(uVar2,4,&UNK_1807d3958,&UNK_1807d3870,0xbd5);
    }
  }
  else {
    FUN_1806ac560(param_2,lVar4);
    lVar3 = FUN_180746068(0x90,0x180878bb9);
    if (lVar3 != 0) {
      lVar5 = FUN_1806ac7e0(lVar3,&UNK_1807d2c60);
    }
    if (lVar5 != 0) {
      FUN_1806ac560(lVar4,lVar5);
      FUN_1806aca10(lVar5,&UNK_1807d1d64,*param_3);
      puVar6 = (undefined8 *)(param_3 + 6);
      if (0xf < *(ulonglong *)(param_3 + 0xc)) {
        puVar6 = (undefined8 *)*puVar6;
      }
      lVar4 = FUN_1806adcb0(lVar5 + 0x50,&UNK_1807d1d70);
      lVar3 = -1;
      if (lVar4 != 0) {
        lVar7 = -1;
        do {
          lVar7 = lVar7 + 1;
        } while (*(char *)((longlong)puVar6 + lVar7) != '\0');
        FUN_1806aba90(lVar4 + 0x28,puVar6);
      }
      FUN_1806aca10(lVar5,&UNK_1807d2030,param_3[1]);
      FUN_1806aca10(lVar5,&UNK_1807d2170,param_3[2]);
      puVar6 = (undefined8 *)(param_3 + 0xe);
      if (0xf < *(ulonglong *)(param_3 + 0x14)) {
        puVar6 = (undefined8 *)*puVar6;
      }
      lVar4 = FUN_1806adcb0(lVar5 + 0x50,&UNK_1807d1de8);
      if (lVar4 != 0) {
        do {
          lVar3 = lVar3 + 1;
        } while (*(char *)((longlong)puVar6 + lVar3) != '\0');
        FUN_1806aba90(lVar4 + 0x28,puVar6,lVar3);
      }
      FUN_1806aca10(lVar5,&UNK_1807d2160,param_3[3]);
      FUN_1806aca10(lVar5,&UNK_1807d2150,param_3[4]);
      return 0;
    }
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      FUN_18057a4b0(uVar2,4,&UNK_1807d3920,&UNK_1807d3870,0xbdf);
      return 0xe0000003;
    }
  }
  return 0xe0000003;
}

