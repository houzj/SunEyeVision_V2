
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f81b0(longlong *param_1,ulonglong *param_2)

{
  byte bVar1;
  longlong *plVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  ulonglong uVar6;
  longlong *plVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  undefined1 auStack_f8 [32];
  undefined1 uStack_d8;
  undefined1 auStack_d7 [3];
  int aiStack_d4 [3];
  longlong alStack_c8 [2];
  undefined1 auStack_b8 [56];
  undefined1 auStack_80 [56];
  ulonglong uStack_48;
  
  alStack_c8[1] = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_f8;
  uVar6 = 0;
  aiStack_d4[1] = 0;
  uVar8 = uVar6;
  uVar9 = uVar6;
  do {
    if ((int)uVar8 == 0x46) goto code_r0x0001806f8418;
    if (*param_1 == param_1[1]) {
      do {
        if ((0 < *(int *)((longlong)param_1 + 0x2c)) || (0 < *(int *)((longlong)param_1 + 0x1c))) {
code_r0x0001806f83f2:
          if (((int)param_1[6] <= (int)param_1[3] - *(int *)((longlong)param_1 + 0x2c)) &&
             ((int)param_1[6] != (int)param_1[5])) {
            FUN_1806f7950(param_1);
          }
          goto code_r0x0001806f8418;
        }
        plVar7 = param_1 + 5;
        if ((int)param_1[3] == (int)*plVar7) goto code_r0x0001806f83f2;
        if ((-1 < *(int *)((longlong)param_1 + 0x34)) &&
           (*(int *)((longlong)param_1 + 0x34) <= (int)param_1[3])) {
          auStack_d7[0] = 0;
          uVar5 = func_0x0001806e5510(auStack_b8,1,&UNK_18076a0c0,0x25c);
          uVar5 = FUN_1806e5700(uVar5,&UNK_18076a220);
          uVar5 = FUN_1806e5670(uVar5,(int)param_1[6]);
          uVar5 = FUN_1806e5700(uVar5,&UNK_18076a280);
          func_0x0001806e5630(auStack_d7,uVar5);
          FUN_1806e55d0(auStack_b8);
          *(undefined4 *)((longlong)param_1 + 0x34) = 0xfffffffe;
        }
        plVar2 = (longlong *)param_1[2];
        do {
          cVar3 = (**(code **)(*plVar2 + 8))(plVar2,alStack_c8,aiStack_d4);
          if (cVar3 == '\0') {
            *param_1 = 0;
            param_1[1] = 0;
            goto code_r0x0001806f8418;
          }
        } while (aiStack_d4[0] == 0);
        *param_1 = alStack_c8[0];
        param_1[1] = alStack_c8[0] + aiStack_d4[0];
        if (aiStack_d4[0] < 0) {
          uStack_d8 = 0;
          uVar5 = func_0x0001806e5510(auStack_80,3,&UNK_18076a0c0,0x26d);
          uVar6 = 2;
          aiStack_d4[1] = 2;
          uVar5 = FUN_1806e5700(uVar5,&UNK_18076a340);
          func_0x0001806e5630(&uStack_d8,uVar5);
        }
        if (uVar6 != 0) {
          uVar6 = 0;
          FUN_1806e55d0(auStack_80);
        }
        iVar4 = (int)param_1[3];
        if (0x7fffffff - aiStack_d4[0] < iVar4) {
          iVar4 = iVar4 + -0x7fffffff + aiStack_d4[0];
          *(int *)((longlong)param_1 + 0x1c) = iVar4;
          param_1[1] = param_1[1] - (longlong)iVar4;
          *(undefined4 *)(param_1 + 3) = 0x7fffffff;
        }
        else {
          *(int *)(param_1 + 3) = iVar4 + aiStack_d4[0];
        }
        param_1[1] = param_1[1] + (longlong)*(int *)((longlong)param_1 + 0x2c);
        if ((int)param_1[6] < (int)*plVar7) {
          plVar7 = param_1 + 6;
        }
        if ((int)*plVar7 < (int)param_1[3]) {
          iVar4 = (int)param_1[3] - (int)*plVar7;
          *(int *)((longlong)param_1 + 0x2c) = iVar4;
          param_1[1] = param_1[1] - (longlong)iVar4;
        }
        else {
          *(undefined4 *)((longlong)param_1 + 0x2c) = 0;
        }
      } while (*param_1 == param_1[1]);
    }
    bVar1 = *(byte *)*param_1;
    uVar9 = uVar9 | (ulonglong)(bVar1 & 0x7f) << ((byte)uVar8 & 0x3f);
    *param_1 = (longlong)((byte *)*param_1 + 1);
    uVar8 = (ulonglong)((int)uVar8 + 7);
  } while ((char)bVar1 < '\0');
  *param_2 = uVar9;
code_r0x0001806f8418:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_f8);
  return;
}

