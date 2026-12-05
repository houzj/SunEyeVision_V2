
longlong FUN_180024850(longlong param_1,char param_2)

{
  int *piVar1;
  int *piVar2;
  longlong lVar3;
  
  if (param_2 != '\0') {
    piVar1 = *(int **)(param_1 + 0x378);
    for (piVar2 = piVar1; (piVar2 != *(int **)(param_1 + 0x380) && (*piVar2 != -1));
        piVar2 = piVar2 + 1) {
    }
    lVar3 = (longlong)piVar2 - (longlong)piVar1 >> 2;
    if (lVar3 == (longlong)*(int **)(param_1 + 0x380) - (longlong)piVar1 >> 2) {
      FUN_180024960(param_1,CONCAT71((int7)((longlong)piVar2 - (longlong)piVar1 >> 10),1));
      piVar1 = *(int **)(param_1 + 0x378);
      for (piVar2 = piVar1; (piVar2 != *(int **)(param_1 + 0x380) && (*piVar2 != -1));
          piVar2 = piVar2 + 1) {
      }
      lVar3 = (longlong)piVar2 - (longlong)piVar1 >> 2;
    }
    piVar1[lVar3] = -2;
    return lVar3;
  }
  piVar1 = *(int **)(param_1 + 0x390);
  for (piVar2 = piVar1; (piVar2 != *(int **)(param_1 + 0x398) && (*piVar2 != -1));
      piVar2 = piVar2 + 1) {
  }
  lVar3 = (longlong)piVar2 - (longlong)piVar1 >> 2;
  if (lVar3 == (longlong)*(int **)(param_1 + 0x398) - (longlong)piVar1 >> 2) {
    FUN_180024960(param_1,0);
    piVar1 = *(int **)(param_1 + 0x390);
    for (piVar2 = piVar1; (piVar2 != *(int **)(param_1 + 0x398) && (*piVar2 != -1));
        piVar2 = piVar2 + 1) {
    }
    lVar3 = (longlong)piVar2 - (longlong)piVar1 >> 2;
  }
  piVar1[lVar3] = -2;
  return lVar3;
}

