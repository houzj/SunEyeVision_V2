
void FUN_180043b90(undefined8 param_1,int param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  int iVar5;
  
  iVar5 = FUN_180058190();
  if (iVar5 == 0) {
    if (param_2 == 10999) {
      if ((DAT_1802b4120 & 1) == 0) {
        DAT_1802b4120 = DAT_1802b4120 | 1;
        FUN_1800e39c0();
        atexit(thunk_FUN_1800e3ac0);
      }
      puVar2 = (undefined8 *)*DAT_1802b4130;
      while (puVar2 != DAT_1802b4130) {
        if (puVar2[6] != 0) {
          FUN_18006c210(param_1,10999,param_4);
          return;
        }
        if (*(char *)((longlong)puVar2 + 0x19) == '\0') {
          puVar3 = (undefined8 *)puVar2[2];
          if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
            cVar1 = *(char *)((longlong)*puVar3 + 0x19);
            puVar2 = puVar3;
            puVar3 = (undefined8 *)*puVar3;
            while (cVar1 == '\0') {
              cVar1 = *(char *)((longlong)*puVar3 + 0x19);
              puVar2 = puVar3;
              puVar3 = (undefined8 *)*puVar3;
            }
          }
          else {
            cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
            puVar4 = (undefined8 *)puVar2[1];
            puVar3 = puVar2;
            while ((puVar2 = puVar4, cVar1 == '\0' && (puVar3 == (undefined8 *)puVar2[2]))) {
              cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
              puVar4 = (undefined8 *)puVar2[1];
              puVar3 = puVar2;
            }
          }
        }
      }
    }
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    FUN_1801285e0();
  }
  return;
}

