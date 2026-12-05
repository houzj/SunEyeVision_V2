
undefined4 FUN_1807420f0(undefined8 *param_1,longlong *param_2)

{
  int iVar1;
  undefined4 uVar2;
  undefined8 *puVar3;
  longlong lVar4;
  
  uVar2 = 0;
  if (param_1 == (undefined8 *)0x0) {
    uVar2 = 0x16;
  }
  else if (((param_2 == (longlong *)0x0) || ((int *)*param_2 == (int *)0x0)) ||
          (*(int *)*param_2 != 1)) {
    puVar3 = (undefined8 *)calloc(1);
    if (puVar3 == (undefined8 *)0x0) {
      uVar2 = 0xc;
    }
    else {
      *puVar3 = 0;
      puVar3[5] = 0;
      if ((param_2 == (longlong *)0x0) || (*param_2 == 0)) {
        *(undefined4 *)(puVar3 + 1) = 0;
      }
      else {
        iVar1 = *(int *)(*param_2 + 4);
        *(int *)(puVar3 + 1) = iVar1;
        if (*(int *)(*param_2 + 8) == 1) {
          *(int *)(puVar3 + 1) = -1 - iVar1;
          lVar4 = malloc(0x20);
          puVar3[5] = lVar4;
          *(undefined4 *)(lVar4 + 8) = 0;
          *(undefined8 **)puVar3[5] = puVar3;
          *(undefined8 *)(puVar3[5] + 0x18) = 0;
          *(undefined8 *)(puVar3[5] + 0x10) = 0;
        }
      }
      puVar3[2] = 0;
      lVar4 = CreateEventA(0,0,0,0);
      puVar3[4] = lVar4;
      if (lVar4 == 0) {
        uVar2 = 0x1c;
        free(puVar3);
        puVar3 = (undefined8 *)0x0;
      }
    }
    *param_1 = puVar3;
  }
  else {
    uVar2 = 0x28;
  }
  return uVar2;
}

