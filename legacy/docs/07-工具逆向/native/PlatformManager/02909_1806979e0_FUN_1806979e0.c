
undefined8 * FUN_1806979e0(longlong param_1,int param_2,int param_3)

{
  char cVar1;
  longlong lVar2;
  undefined8 *puVar3;
  undefined8 uVar4;
  undefined *puVar5;
  undefined4 uVar6;
  
  if (param_2 == 2) {
    if (param_3 - 20000U < 1000) {
      lVar2 = FUN_180746068(0x2d8,0x180878bb9);
      if (lVar2 == 0) {
        return (undefined8 *)0x0;
      }
      puVar3 = (undefined8 *)FUN_180650ff0(lVar2);
      return puVar3;
    }
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 == '\0') {
      return (undefined8 *)0x0;
    }
    uVar4 = FUN_18057a310();
    uVar6 = 0x78;
    puVar5 = &UNK_1807e9ab0;
  }
  else if (param_2 == 3) {
    if ((*(int *)(param_1 + 0x54) <= param_3) && (param_3 <= *(int *)(param_1 + 0x58))) {
      puVar3 = (undefined8 *)FUN_180746068(0x218,0x180878bb9);
      if (puVar3 == (undefined8 *)0x0) {
        return (undefined8 *)0x0;
      }
      FUN_180652860(puVar3);
      *puVar3 = &UNK_1807e60b8;
      return puVar3;
    }
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 == '\0') {
      return (undefined8 *)0x0;
    }
    uVar4 = FUN_18057a310();
    uVar6 = 0x83;
    puVar5 = &UNK_1807e9a80;
  }
  else {
    if (param_2 == 4) {
      puVar3 = (undefined8 *)FUN_180746068(0x218,0x180878bb9);
      if (puVar3 == (undefined8 *)0x0) {
        return (undefined8 *)0x0;
      }
      FUN_180652860(puVar3);
      *puVar3 = &UNK_1807e60b8;
      return puVar3;
    }
    if (param_2 == 5) {
      if ((*(int *)(param_1 + 0x5c) <= param_3) && (param_3 <= *(int *)(param_1 + 0x60))) {
        puVar3 = (undefined8 *)FUN_180746068(0x218,0x180878bb9);
        if (puVar3 == (undefined8 *)0x0) {
          return (undefined8 *)0x0;
        }
        FUN_180652860(puVar3);
        *puVar3 = &UNK_1807e60b8;
        return puVar3;
      }
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 == '\0') {
        return (undefined8 *)0x0;
      }
      uVar4 = FUN_18057a310();
      uVar6 = 0x94;
      puVar5 = &UNK_1807e9b08;
    }
    else {
      if (param_2 == 6) {
        puVar3 = (undefined8 *)FUN_180746068(0x218,0x180878bb9);
        if (puVar3 == (undefined8 *)0x0) {
          return (undefined8 *)0x0;
        }
        FUN_180652860(puVar3);
        *puVar3 = &UNK_1807e60b8;
        return puVar3;
      }
      if (param_2 == 7) {
        if ((*(int *)(param_1 + 100) <= param_3) && (param_3 <= *(int *)(param_1 + 0x68))) {
          puVar3 = (undefined8 *)FUN_180746068(0x218,0x180878bb9);
          if (puVar3 == (undefined8 *)0x0) {
            return (undefined8 *)0x0;
          }
          FUN_180652860(puVar3);
          *puVar3 = &UNK_1807e60b8;
          return puVar3;
        }
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 == '\0') {
          return (undefined8 *)0x0;
        }
        uVar4 = FUN_18057a310();
        uVar6 = 0xa5;
        puVar5 = &UNK_1807e9ad8;
      }
      else if (param_2 == 8) {
        if ((*(int *)(param_1 + 0x6c) <= param_3) && (param_3 <= *(int *)(param_1 + 0x70))) {
          puVar3 = (undefined8 *)FUN_180746068(0x218,0x180878bb9);
          if (puVar3 == (undefined8 *)0x0) {
            return (undefined8 *)0x0;
          }
          FUN_180652860(puVar3);
          *puVar3 = &UNK_1807e60b8;
          return puVar3;
        }
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 == '\0') {
          return (undefined8 *)0x0;
        }
        uVar4 = FUN_18057a310();
        uVar6 = 0xb1;
        puVar5 = &UNK_1807e9ad8;
      }
      else if (param_2 == 0x14) {
        if ((*(int *)(param_1 + 0x4c) <= param_3) && (param_3 <= *(int *)(param_1 + 0x50))) {
          lVar2 = FUN_180746068(0x288,0x180878bb9);
          if (lVar2 == 0) {
            return (undefined8 *)0x0;
          }
          puVar3 = (undefined8 *)FUN_180661760(lVar2);
          return puVar3;
        }
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 == '\0') {
          return (undefined8 *)0x0;
        }
        uVar4 = FUN_18057a310();
        uVar6 = 0xbd;
        puVar5 = &UNK_1807e99e8;
      }
      else {
        if ((*(int *)(param_1 + 0x44) <= param_3) && (param_3 <= *(int *)(param_1 + 0x48))) {
          puVar3 = (undefined8 *)FUN_180746068(0x218,0x180878bb9);
          if (puVar3 == (undefined8 *)0x0) {
            return (undefined8 *)0x0;
          }
          FUN_180652860(puVar3);
          *puVar3 = &UNK_1807e60b8;
          return puVar3;
        }
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 == '\0') {
          return (undefined8 *)0x0;
        }
        uVar4 = FUN_18057a310();
        uVar6 = 200;
        puVar5 = &UNK_1807e99c0;
      }
    }
  }
  FUN_18057a4b0(uVar4,4,puVar5,&UNK_1807e9940,uVar6,param_3);
  return (undefined8 *)0x0;
}

