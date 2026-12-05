
undefined8 FUN_18007d820(undefined8 param_1,int *param_2,undefined4 *param_3)

{
  int iVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  int *piVar4;
  longlong lVar5;
  
  memset(param_3,0,0x1d0);
  iVar1 = *param_2;
  if (iVar1 == 0) {
    *param_3 = 0;
  }
  else {
    if (iVar1 == 1) {
      *param_3 = 1;
      lVar5 = 2;
      puVar3 = (undefined8 *)(param_3 + 1);
      piVar4 = param_2 + 1;
      do {
        uVar2 = *(undefined8 *)(piVar4 + 2);
        *puVar3 = *(undefined8 *)piVar4;
        puVar3[1] = uVar2;
        uVar2 = *(undefined8 *)(piVar4 + 6);
        puVar3[2] = *(undefined8 *)(piVar4 + 4);
        puVar3[3] = uVar2;
        uVar2 = *(undefined8 *)(piVar4 + 10);
        puVar3[4] = *(undefined8 *)(piVar4 + 8);
        puVar3[5] = uVar2;
        uVar2 = *(undefined8 *)(piVar4 + 0xe);
        puVar3[6] = *(undefined8 *)(piVar4 + 0xc);
        puVar3[7] = uVar2;
        uVar2 = *(undefined8 *)(piVar4 + 0x12);
        puVar3[8] = *(undefined8 *)(piVar4 + 0x10);
        puVar3[9] = uVar2;
        uVar2 = *(undefined8 *)(piVar4 + 0x16);
        puVar3[10] = *(undefined8 *)(piVar4 + 0x14);
        puVar3[0xb] = uVar2;
        uVar2 = *(undefined8 *)(piVar4 + 0x1a);
        puVar3[0xc] = *(undefined8 *)(piVar4 + 0x18);
        puVar3[0xd] = uVar2;
        uVar2 = *(undefined8 *)(piVar4 + 0x1e);
        puVar3[0xe] = *(undefined8 *)(piVar4 + 0x1c);
        puVar3[0xf] = uVar2;
        lVar5 = lVar5 + -1;
        puVar3 = puVar3 + 0x10;
        piVar4 = piVar4 + 0x20;
      } while (lVar5 != 0);
      return 0;
    }
    if (iVar1 == 2) {
      *param_3 = 2;
      return 0;
    }
    if (iVar1 == 3) {
      *param_3 = 3;
      FUN_18007d920(0,param_2 + 1,param_3 + 1);
      return 0;
    }
  }
  return 0;
}

