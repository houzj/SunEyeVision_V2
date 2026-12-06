
int FUN_18015392c(undefined8 param_1,longlong param_2,int param_3,longlong param_4,longlong param_5,
                 undefined4 param_6)

{
  int iVar1;
  int *piVar2;
  longlong lVar3;
  longlong alStack_28 [2];
  
  alStack_28[0] = 0;
  piVar2 = (int *)func_0x000180746094(100);
  if (piVar2 == (int *)0x0) {
    return 3;
  }
  func_0x000180746604(piVar2 + 2,param_4,0x5c);
  piVar2[1] = 0;
  *piVar2 = *(int *)(param_4 + 0x58) + 0x5c + *(int *)(param_4 + 0x50);
  iVar1 = FUN_180153588(param_1,piVar2,piVar2 + 2,0,0,1,0,param_6);
  if (iVar1 == 0) {
    iVar1 = FUN_1801471a0(param_1,alStack_28,param_6);
    if (iVar1 != 0) {
      if (iVar1 != 9) {
        iVar1 = 0x2000002;
      }
      if (iVar1 != 0) goto code_r0x000180153a49;
    }
    lVar3 = alStack_28[0] + 8;
    if (*(int *)(alStack_28[0] + 0x60) == 0) {
      if ((((param_3 != 1) || (param_2 == 0)) ||
          (iVar1 = FUN_1801534c8(param_2,*(int *)(alStack_28[0] + 0x5c) + lVar3), iVar1 == 0)) &&
         (func_0x000180746604(param_5,lVar3,0x5c), iVar1 == 0)) {
        iVar1 = *(int *)(param_5 + 8);
      }
    }
    else {
      iVar1 = 7;
    }
  }
code_r0x000180153a49:
  func_0x00018074608e(piVar2);
  func_0x00018074608e(alStack_28[0]);
  return iVar1;
}

