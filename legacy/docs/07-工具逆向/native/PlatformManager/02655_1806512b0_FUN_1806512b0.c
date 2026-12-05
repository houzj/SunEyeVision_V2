
undefined4 FUN_1806512b0(longlong param_1,int param_2,undefined8 *param_3)

{
  longlong lVar1;
  undefined8 *puVar2;
  char cVar3;
  undefined4 uVar4;
  undefined8 uVar5;
  
  if (param_2 < 5) {
    if (param_2 == 4) {
      if (param_3 != (undefined8 *)0x0) {
        return 0;
      }
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar5 = FUN_18057a310();
        FUN_18057a4b0(uVar5,4,&UNK_1807e4dc8,&UNK_1807e4ca8,0x51);
        return 0xe0000001;
      }
    }
    else if (param_2 == 1) {
      if (param_3 != (undefined8 *)0x0) {
        uVar4 = FUN_180651540(param_1,param_3);
        return uVar4;
      }
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar5 = FUN_18057a310();
        FUN_18057a4b0(uVar5,4,&UNK_1807e4cd0,&UNK_1807e4ca8,0x32);
      }
    }
    else {
      if (param_2 == 2) {
        return 0;
      }
      if (param_2 != 3) goto code_r0x000180651402;
      if (param_3 != (undefined8 *)0x0) {
        FUN_1806515d0(param_1,param_3,param_3 + 2,param_3 + 4);
        return 0;
      }
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar5 = FUN_18057a310();
        FUN_18057a4b0(uVar5,4,&UNK_1807e4d90,&UNK_1807e4ca8,0x44);
        return 0xe0000001;
      }
    }
  }
  else if (param_2 == 1000) {
    if (param_3 != (undefined8 *)0x0) {
      FUN_180651690(param_1,param_3);
      return 0;
    }
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807e4e08,&UNK_1807e4ca8,0x61);
      return 0xe0000001;
    }
  }
  else {
    if (param_2 != 0x3ea) {
code_r0x000180651402:
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar5 = FUN_18057a310();
        FUN_18057a4b0(uVar5,4,&UNK_1807e4d08,&UNK_1807e4ca8,0x79,param_2);
      }
      return 0xe0000007;
    }
    if (param_3 != (undefined8 *)0x0) {
      lVar1 = param_1 + 0x218;
      if (lVar1 != 0) {
        EnterCriticalSection(lVar1);
      }
      if (param_3 != (undefined8 *)(param_1 + 0x250)) {
        puVar2 = *(undefined8 **)(param_1 + 0x250);
        FUN_1805d2440(param_3,*puVar2,puVar2);
      }
      if (lVar1 == 0) {
        return 0;
      }
      LeaveCriticalSection(lVar1);
      return 0;
    }
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807e4e40,&UNK_1807e4ca8,0x6e);
      return 0xe0000001;
    }
  }
  return 0xe0000001;
}

