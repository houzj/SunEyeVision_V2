
int FUN_1801471a0(longlong param_1,undefined8 *param_2,int param_3)

{
  int *piVar1;
  int iVar2;
  int iStack_4;
  
  piVar1 = *(int **)(param_1 + 0x10);
  piVar1[0xb0] = 0;
  piVar1[0xb4] = 0;
  piVar1[0xb5] = 0;
  iVar2 = FUN_18014d3f8(piVar1 + 2,FUN_1801478e0,FUN_1801476a0);
  if (iVar2 == 0) {
    if ((param_3 != -1) && (*piVar1 == 2)) {
      *(longlong *)(piVar1 + 0x74) = param_1;
      FUN_18014fa30(piVar1 + 0x72,FUN_180147940,param_3,0);
    }
    if (*(longlong *)(piVar1 + 0xb2) == 0) {
      FUN_180148e5c(*(undefined8 *)(piVar1 + 0x92),0);
      if (piVar1[0xb0] == 0) {
        *param_2 = *(undefined8 *)(piVar1 + 0xb4);
        return 0;
      }
      if (*(longlong *)(piVar1 + 0xb4) != 0) {
        func_0x00018074608e(*(undefined8 *)(piVar1 + 0xb4));
        piVar1[0xb4] = 0;
        piVar1[0xb5] = 0;
      }
      *param_2 = 0;
    }
    iStack_4 = piVar1[0xb0];
  }
  else {
    iStack_4 = 1;
  }
  return iStack_4;
}

