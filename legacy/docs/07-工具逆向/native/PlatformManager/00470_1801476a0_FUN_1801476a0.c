
void FUN_1801476a0(longlong param_1,longlong param_2,longlong param_3)

{
  int *piVar1;
  int *piVar2;
  int iStack_24;
  
  piVar1 = *(int **)(param_1 + 8);
  iStack_24 = 0;
  if (*piVar1 == 2) {
    FUN_18014fae0(piVar1 + 0x72);
  }
  if (param_2 < 0) {
    piVar1[0xb0] = 1;
    if (((*(longlong *)(piVar1 + 0xb2) != 0) &&
        ((**(code **)(piVar1 + 0xb2))(0,*(undefined8 *)(piVar1 + 0x9a),0,0), *piVar1 == 4)) &&
       (piVar1[0x70] != 0)) {
      FUN_180149de4(piVar1 + 2,FUN_180147ee0);
    }
  }
  else {
    piVar1[0xb0] = 0;
    while( true ) {
      piVar2 = (int *)(*(longlong *)(param_3 + 8) + (longlong)iStack_24);
      iStack_24 = *piVar2 + 8 + iStack_24;
      if (param_2 < iStack_24) break;
      *(int **)(piVar1 + 0xb4) = piVar2;
      if (((*(longlong *)(piVar1 + 0xb2) == 0) || (piVar1[0x70] == 0)) ||
         ((**(code **)(piVar1 + 0xb2))(3,*(undefined8 *)(piVar1 + 0x9a),piVar2,piVar1[0xb0]),
         param_2 <= iStack_24)) goto code_r0x000180147883;
    }
    piVar1[0xb0] = 3;
code_r0x000180147883:
    if (*(longlong *)(piVar1 + 0xb2) != 0) {
      func_0x00018074608e(*(undefined8 *)(param_3 + 8));
    }
  }
  if (*(longlong *)(piVar1 + 0xb2) == 0) {
    func_0x00018014d458(piVar1 + 2);
  }
  return;
}

