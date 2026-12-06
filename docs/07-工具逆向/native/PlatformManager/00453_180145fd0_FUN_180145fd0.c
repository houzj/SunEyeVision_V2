
int FUN_180145fd0(longlong param_1)

{
  int *piVar1;
  int iVar2;
  undefined4 auStack_58 [2];
  int *piStack_50;
  code *pcStack_48;
  undefined4 uStack_28;
  int iStack_24;
  longlong lStack_20;
  longlong lStack_10;
  longlong lStack_8;
  
  piVar1 = *(int **)(param_1 + 0x10);
  lStack_20 = param_1;
  iStack_24 = func_0x000180002cf8(param_1 + 8);
  if (iStack_24 == 0) {
    if (**(int **)(lStack_20 + 0x10) == 0) {
      func_0x00018074608e(*(undefined8 *)(lStack_20 + 0x10));
      *(undefined8 *)(lStack_20 + 0x10) = 0;
      return 0;
    }
    piVar1[0x70] = 0;
    if (((*piVar1 == 3) || (*piVar1 == 1)) || (*piVar1 == 4)) {
      iVar2 = func_0x000180148640();
      if (iVar2 == piVar1[0x96]) {
        FUN_180149de4(piVar1 + 2,FUN_1801463a0);
      }
      else {
        auStack_58[0] = 2;
        piStack_50 = piVar1 + 2;
        pcStack_48 = FUN_1801463a0;
        if (*piVar1 == 4) {
          FUN_180149de4(piVar1 + 0x72,0);
        }
        FUN_180145da8(**(undefined8 **)(piVar1 + 0x92),auStack_58);
        FUN_1801487d4(*(undefined8 *)(piVar1 + 0x98));
      }
    }
    else if (*piVar1 == 2) {
      FUN_180149de4(piVar1 + 0x72,0);
      FUN_180149de4(piVar1 + 2,0);
    }
    if (*(longlong *)(piVar1 + 0x92) != 0) {
      if (*piVar1 == 2) {
        uStack_28 = FUN_180148e5c(*(undefined8 *)(piVar1 + 0x92),0);
        lStack_10 = *(longlong *)(piVar1 + 0x92);
        if (*(longlong *)(lStack_10 + 0x40) != 0) {
          CloseHandle(*(undefined8 *)(lStack_10 + 0x40));
          *(undefined8 *)(lStack_10 + 0x40) = 0;
        }
        FUN_180148c6c(lStack_10);
        uStack_28 = 0;
        piVar1[0x92] = 0;
        piVar1[0x93] = 0;
        func_0x00018074608e(piVar1);
        *(undefined8 *)(lStack_20 + 0x10) = 0;
      }
      else if ((*piVar1 == 1) || (*piVar1 == 4)) {
        FUN_180145f50(piVar1);
        func_0x00018074608e(*(undefined8 *)(piVar1 + 0x98));
        piVar1[0x98] = 0;
        piVar1[0x99] = 0;
        FUN_180145ea0(**(undefined8 **)(piVar1 + 0x92));
        func_0x00018074608e(**(undefined8 **)(piVar1 + 0x92));
        **(undefined8 **)(piVar1 + 0x92) = 0;
        lStack_8 = *(longlong *)(piVar1 + 0x92);
        if (*(longlong *)(lStack_8 + 0x40) != 0) {
          CloseHandle(*(undefined8 *)(lStack_8 + 0x40));
          *(undefined8 *)(lStack_8 + 0x40) = 0;
        }
        FUN_180148c6c(lStack_8);
        uStack_28 = 0;
        piVar1[0x92] = 0;
        piVar1[0x93] = 0;
        func_0x00018074608e(piVar1);
        *(undefined8 *)(lStack_20 + 0x10) = 0;
      }
    }
  }
  return iStack_24;
}

