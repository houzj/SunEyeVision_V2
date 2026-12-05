
/* WARNING: Removing unreachable block (ram,0x0001807391de) */

undefined8 * FUN_180739080(undefined8 param_1,int param_2,undefined8 *param_3,undefined8 *param_4)

{
  undefined4 uVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  int iVar9;
  longlong lVar10;
  longlong lVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  undefined8 uVar15;
  undefined1 auStack_10118 [16];
  undefined4 uStack_10108;
  undefined4 uStack_100a8;
  undefined *puStack_10;
  
  puStack_10 = &UNK_1807390a7;
  lVar10 = FUN_180746640();
  lVar10 = -lVar10;
  iVar9 = 0;
  *(undefined8 *)(&stack0x00000068 + lVar10) = 0;
  *(undefined8 *)(&stack0x00000060 + lVar10) = 0;
  if (param_4 == (undefined8 *)0x0) {
    *(undefined **)((longlong)&puStack_10 + lVar10) = &UNK_1807390cd;
    func_0x00018073b9b0(&stack0x00000018 + lVar10);
  }
  else {
    uVar15 = param_4[1];
    uVar4 = param_4[2];
    uVar5 = param_4[3];
    *(undefined8 *)(&stack0x00000018 + lVar10) = *param_4;
    *(undefined8 *)(&stack0x00000020 + lVar10) = uVar15;
    *(undefined8 *)(&stack0x00000028 + lVar10) = uVar4;
    *(undefined8 *)(&stack0x00000030 + lVar10) = uVar5;
    uVar15 = param_4[5];
    uVar4 = param_4[6];
    uVar5 = param_4[7];
    *(undefined8 *)(&stack0x00000038 + lVar10) = param_4[4];
    *(undefined8 *)(&stack0x00000040 + lVar10) = uVar15;
    *(undefined8 *)(&stack0x00000048 + lVar10) = uVar4;
    *(undefined8 *)(&stack0x00000050 + lVar10) = uVar5;
    uVar1 = *(undefined4 *)((longlong)param_4 + 0x44);
    uVar2 = *(undefined4 *)(param_4 + 9);
    uVar3 = *(undefined4 *)((longlong)param_4 + 0x4c);
    uVar15 = param_4[10];
    *(undefined4 *)(&stack0x00000058 + lVar10) = *(undefined4 *)(param_4 + 8);
    *(undefined4 *)(&stack0x0000005c + lVar10) = uVar1;
    *(undefined4 *)(&stack0x00000060 + lVar10) = uVar2;
    *(undefined4 *)(&stack0x00000064 + lVar10) = uVar3;
    *(undefined8 *)(&stack0x00000068 + lVar10) = uVar15;
  }
  uVar15 = 7;
  if (param_2 == 0) {
    uVar15 = 0xb;
  }
  *(undefined **)((longlong)&puStack_10 + lVar10) = &UNK_18073912a;
  lVar11 = func_0x00018073b8d0(&stack0x00000018 + lVar10,param_1,uVar15);
  *(longlong *)(&stack0x00000070 + lVar10) = lVar11;
  if (lVar11 != 0) {
    if (param_2 == 1) {
      *(undefined **)((longlong)&puStack_10 + lVar10) = &UNK_18073914d;
      func_0x00018073b8f0(&stack0x00000018 + lVar10,lVar11,0,2);
      lVar11 = *(longlong *)(&stack0x00000070 + lVar10);
    }
    *(undefined **)((longlong)&puStack_10 + lVar10) = &UNK_18073915f;
    FUN_18073b920(&stack0x00000018 + lVar10,lVar11);
    uStack_10108 = 0;
    uStack_100a8 = 0;
    *(undefined **)((longlong)&puStack_10 + lVar10) = &UNK_180739183;
    func_0x000180738330(auStack_10118);
    *(undefined **)((longlong)&puStack_10 + lVar10) = &UNK_18073918e;
    puVar12 = (undefined8 *)malloc(0x10168);
    if (puVar12 != (undefined8 *)0x0) {
      if (param_2 == 2) {
        *(undefined **)((longlong)&puStack_10 + lVar10) = &UNK_1807391c4;
        iVar9 = FUN_180737710(&stack0x00000018 + lVar10);
      }
      if (param_3 != (undefined8 *)0x0) {
        *param_3 = 0;
      }
      if (iVar9 != 0) {
        *(undefined **)((longlong)&puStack_10 + lVar10) = &UNK_1807391ed;
        free(puVar12);
        return (undefined8 *)0x0;
      }
      lVar11 = 0x202;
      puVar7 = (undefined8 *)(&stack0x00000018 + lVar10);
      puVar8 = puVar12;
      do {
        puVar14 = puVar8;
        puVar13 = puVar7;
        uVar15 = puVar13[1];
        uVar4 = puVar13[2];
        uVar5 = puVar13[3];
        *puVar14 = *puVar13;
        puVar14[1] = uVar15;
        uVar15 = puVar13[4];
        uVar6 = puVar13[5];
        puVar14[2] = uVar4;
        puVar14[3] = uVar5;
        uVar4 = puVar13[6];
        uVar5 = puVar13[7];
        puVar14[4] = uVar15;
        puVar14[5] = uVar6;
        uVar15 = puVar13[8];
        uVar6 = puVar13[9];
        puVar14[6] = uVar4;
        puVar14[7] = uVar5;
        uVar4 = puVar13[10];
        uVar5 = puVar13[0xb];
        puVar14[8] = uVar15;
        puVar14[9] = uVar6;
        uVar15 = puVar13[0xc];
        uVar6 = puVar13[0xd];
        puVar14[10] = uVar4;
        puVar14[0xb] = uVar5;
        uVar4 = puVar13[0xe];
        uVar5 = puVar13[0xf];
        puVar14[0xc] = uVar15;
        puVar14[0xd] = uVar6;
        puVar14[0xe] = uVar4;
        puVar14[0xf] = uVar5;
        lVar11 = lVar11 + -1;
        puVar7 = puVar13 + 0x10;
        puVar8 = puVar14 + 0x10;
      } while (lVar11 != 0);
      uVar15 = puVar13[0x11];
      uVar4 = puVar13[0x12];
      uVar5 = puVar13[0x13];
      puVar14[0x10] = puVar13[0x10];
      puVar14[0x11] = uVar15;
      uVar15 = puVar13[0x14];
      uVar6 = puVar13[0x15];
      puVar14[0x12] = uVar4;
      puVar14[0x13] = uVar5;
      uVar4 = puVar13[0x16];
      uVar5 = puVar13[0x17];
      puVar14[0x14] = uVar15;
      puVar14[0x15] = uVar6;
      uVar15 = puVar13[0x18];
      uVar6 = puVar13[0x19];
      puVar14[0x16] = uVar4;
      puVar14[0x17] = uVar5;
      uVar4 = puVar13[0x1a];
      uVar5 = puVar13[0x1b];
      puVar14[0x18] = uVar15;
      puVar14[0x19] = uVar6;
      uVar15 = puVar13[0x1c];
      puVar14[0x1a] = uVar4;
      puVar14[0x1b] = uVar5;
      puVar14[0x1c] = uVar15;
      return puVar12;
    }
    *(undefined **)((longlong)&puStack_10 + lVar10) = &UNK_1807391a4;
    (**(code **)(&stack0x00000040 + lVar10))
              (*(undefined8 *)(&stack0x00000050 + lVar10),*(undefined8 *)(&stack0x00000070 + lVar10)
              );
  }
  return (undefined8 *)0x0;
}

