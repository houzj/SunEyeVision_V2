
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18072b800(undefined8 *param_1,char *param_2,longlong param_3,undefined8 param_4,
                  undefined8 param_5,undefined8 param_6,undefined8 param_7,undefined8 param_8,
                  undefined8 param_9,undefined8 param_10,undefined8 param_11,undefined8 param_12)

{
  char cVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  ulonglong uVar5;
  undefined8 *puVar6;
  char *pcVar7;
  int iVar8;
  undefined8 *puVar9;
  longlong lVar10;
  longlong alStack_238 [25];
  undefined *puStack_170;
  undefined1 auStack_168 [32];
  undefined1 auStack_148 [4];
  undefined4 uStack_144;
  undefined8 uStack_140;
  undefined1 uStack_138;
  undefined7 uStack_137;
  undefined8 uStack_128;
  ulonglong uStack_120;
  undefined1 uStack_118;
  undefined7 uStack_117;
  undefined8 uStack_108;
  ulonglong uStack_100;
  undefined1 auStack_f8 [64];
  longlong alStack_b8 [10];
  undefined8 uStack_68;
  ulonglong uStack_58;
  
  uStack_140 = 0xfffffffffffffffe;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_168;
  puVar6 = (undefined8 *)0x0;
  uStack_144 = 0;
  alStack_b8[0] = param_3;
  alStack_b8[1] = param_4;
  alStack_b8[2] = param_5;
  alStack_b8[3] = param_6;
  alStack_b8[4] = param_7;
  alStack_b8[5] = param_8;
  alStack_b8[6] = param_9;
  alStack_b8[7] = param_10;
  alStack_b8[8] = param_11;
  alStack_b8[9] = param_12;
  uStack_68 = 0;
  puVar4 = puVar6;
  puVar9 = puVar6;
  if (*param_2 != '\0') {
    do {
      iVar8 = (int)puVar9;
      if (*(char *)((longlong)puVar4 + (longlong)param_2) == '$') {
        cVar1 = param_2[(longlong)puVar4 + 1];
        if ((byte)(cVar1 - 0x30U) < 10) {
          if (*(int *)(alStack_b8[cVar1 + -0x30] + 8) == -1) {
            uStack_120 = 0xf;
            uStack_128 = 0;
            uStack_138 = 0;
            lVar10 = -1;
            do {
              lVar10 = lVar10 + 1;
            } while (param_2[lVar10] != '\0');
            puStack_170 = &UNK_18072b936;
            FUN_180577de0(&uStack_138,param_2);
            auStack_148[0] = 0;
            puStack_170 = &UNK_18072b94c;
            uVar2 = FUN_180700a50(&uStack_118,&uStack_138);
            puStack_170 = &UNK_18072b96a;
            uVar3 = func_0x0001806e5510(auStack_f8,2,&UNK_1807715c0);
            puVar4 = puVar6;
            while ((param_3 != 0 && (*(int *)(param_3 + 8) != -1))) {
              puVar4 = (undefined8 *)(ulonglong)((int)puVar4 + 1);
              puVar6 = (undefined8 *)((longlong)puVar6 + 1);
              param_3 = alStack_b8[(longlong)puVar6];
            }
            puStack_170 = &UNK_18072b99a;
            uVar3 = FUN_1806e5700(uVar3,&UNK_180771608);
            puStack_170 = &UNK_18072b9a4;
            uVar3 = FUN_1806e5670(uVar3,cVar1 + -0x30);
            puStack_170 = &UNK_18072b9b3;
            uVar3 = FUN_1806e5700(uVar3,&UNK_180771640);
            puStack_170 = &UNK_18072b9bd;
            uVar3 = FUN_1806e5670(uVar3,puVar4);
            puStack_170 = &UNK_18072b9cc;
            uVar3 = FUN_1806e5700(uVar3,&UNK_180771650);
            puStack_170 = &UNK_18072b9d7;
            uVar2 = FUN_1806e5640(uVar3,uVar2);
            puStack_170 = &UNK_18072b9e6;
            uVar2 = FUN_1806e5700(uVar2,&UNK_180765bd0);
            puStack_170 = &UNK_18072b9f3;
            func_0x0001806e5630(auStack_148,uVar2);
            puStack_170 = &UNK_18072b9fe;
            FUN_1806e55d0(auStack_f8);
            if (0xf < uStack_100) {
              puStack_170 = &UNK_18072ba11;
              func_0x000180745cac(CONCAT71(uStack_117,uStack_118));
            }
code_r0x00018072ba24:
            uStack_100 = 0xf;
            uStack_108 = 0;
            uStack_118 = 0;
            if (0xf < uStack_120) {
              puStack_170 = &UNK_18072ba3a;
              func_0x000180745cac(CONCAT71(uStack_137,uStack_138));
            }
            goto code_r0x00018072bbd0;
          }
          puVar9 = (undefined8 *)(ulonglong)(uint)(iVar8 + *(int *)(alStack_b8[cVar1 + -0x30] + 8));
          puVar4 = (undefined8 *)((longlong)puVar4 + 1);
        }
        else {
          if (cVar1 != '$') {
            uStack_120 = 0xf;
            uStack_128 = 0;
            uStack_138 = 0;
            lVar10 = -1;
            do {
              lVar10 = lVar10 + 1;
            } while (param_2[lVar10] != '\0');
            puStack_170 = &UNK_18072ba6b;
            FUN_180577de0(&uStack_138,param_2);
            auStack_148[0] = 0;
            puStack_170 = &UNK_18072ba81;
            uVar2 = FUN_180700a50(&uStack_118,&uStack_138);
            puStack_170 = &UNK_18072ba9f;
            uVar3 = func_0x0001806e5510(auStack_f8,2,&UNK_1807715c0);
            puStack_170 = &UNK_18072baaf;
            uVar3 = FUN_1806e5700(uVar3,&UNK_180771680);
            puStack_170 = &UNK_18072baba;
            uVar2 = FUN_1806e5640(uVar3,uVar2);
            puStack_170 = &UNK_18072bac9;
            uVar2 = FUN_1806e5700(uVar2,&UNK_180765bd0);
            puStack_170 = &UNK_18072bad6;
            func_0x0001806e5630(auStack_148,uVar2);
            puStack_170 = &UNK_18072bae1;
            FUN_1806e55d0(auStack_f8);
            if (0xf < uStack_100) {
              puStack_170 = &UNK_18072baf4;
              func_0x000180745cac(CONCAT71(uStack_117,uStack_118));
            }
            goto code_r0x00018072ba24;
          }
          puVar9 = (undefined8 *)(ulonglong)(iVar8 + 1);
          puVar4 = (undefined8 *)((longlong)puVar4 + 1);
        }
      }
      else {
        puVar9 = (undefined8 *)(ulonglong)(iVar8 + 1);
      }
      puVar4 = (undefined8 *)((longlong)puVar4 + 1);
    } while (*(char *)((longlong)puVar4 + (longlong)param_2) != '\0');
    if ((int)puVar9 != 0) {
      iVar8 = *(int *)(param_1 + 2);
      uVar5 = (ulonglong)(iVar8 + (int)puVar9);
      if ((ulonglong)param_1[2] < uVar5) {
        puStack_170 = &UNK_18072bb54;
        FUN_180581f70(param_1,uVar5 - param_1[2],0);
      }
      else {
        param_1[2] = uVar5;
        puVar4 = param_1;
        if (0xf < (ulonglong)param_1[3]) {
          puVar4 = (undefined8 *)*param_1;
        }
        *(undefined1 *)(uVar5 + (longlong)puVar4) = 0;
      }
      puVar4 = puVar6;
      if ((param_1[2] != 0) && (puVar4 = param_1, 0xf < (ulonglong)param_1[3])) {
        puVar4 = (undefined8 *)*param_1;
      }
      pcVar7 = (char *)((longlong)puVar4 + (longlong)iVar8);
      cVar1 = *param_2;
      while (cVar1 != '\0') {
        if (*(char *)((longlong)puVar6 + (longlong)param_2) == '$') {
          cVar1 = param_2[(longlong)puVar6 + 1];
          if ((byte)(cVar1 - 0x30U) < 10) {
            puVar4 = (undefined8 *)alStack_238[cVar1];
            puStack_170 = &UNK_18072bba6;
            func_0x000180746604(pcVar7,*puVar4,(longlong)*(int *)(puVar4 + 1));
            pcVar7 = pcVar7 + *(int *)(puVar4 + 1);
            puVar6 = (undefined8 *)((longlong)puVar6 + 1);
          }
          else if (cVar1 == '$') {
            *pcVar7 = '$';
            pcVar7 = pcVar7 + 1;
            puVar6 = (undefined8 *)((longlong)puVar6 + 1);
          }
        }
        else {
          *pcVar7 = *(char *)((longlong)puVar6 + (longlong)param_2);
          pcVar7 = pcVar7 + 1;
        }
        puVar6 = (undefined8 *)((longlong)puVar6 + 1);
        cVar1 = *(char *)((longlong)puVar6 + (longlong)param_2);
      }
    }
  }
code_r0x00018072bbd0:
  puStack_170 = &UNK_18072bbdc;
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_168);
  return;
}

