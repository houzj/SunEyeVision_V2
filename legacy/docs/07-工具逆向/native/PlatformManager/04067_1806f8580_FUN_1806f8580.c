
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f8580(longlong *param_1)

{
  int iVar1;
  longlong *plVar2;
  char cVar3;
  undefined8 uVar4;
  undefined1 auStack_88 [32];
  undefined1 auStack_68 [4];
  int aiStack_64 [3];
  longlong alStack_58 [2];
  undefined1 auStack_48 [56];
  ulonglong uStack_10;
  
  alStack_58[1] = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  aiStack_64[1] = 0;
  if (((*(int *)((longlong)param_1 + 0x2c) < 1) && (*(int *)((longlong)param_1 + 0x1c) < 1)) &&
     ((int)param_1[3] != (int)param_1[5])) {
    if ((-1 < *(int *)((longlong)param_1 + 0x34)) &&
       (*(int *)((longlong)param_1 + 0x34) <= (int)param_1[3])) {
      auStack_68[0] = 0;
      uVar4 = func_0x0001806e5510(auStack_48,1,&UNK_18076a0c0,0x25c);
      uVar4 = FUN_1806e5700(uVar4,&UNK_18076a220);
      uVar4 = FUN_1806e5670(uVar4,(int)param_1[6]);
      uVar4 = FUN_1806e5700(uVar4,&UNK_18076a280);
      func_0x0001806e5630(auStack_68,uVar4);
      FUN_1806e55d0(auStack_48);
      *(undefined4 *)((longlong)param_1 + 0x34) = 0xfffffffe;
    }
    plVar2 = (longlong *)param_1[2];
    do {
      cVar3 = (**(code **)(*plVar2 + 8))(plVar2,alStack_58,aiStack_64);
      if (cVar3 == '\0') {
        *param_1 = 0;
        param_1[1] = 0;
        goto code_r0x0001806f8742;
      }
    } while (aiStack_64[0] == 0);
    *param_1 = alStack_58[0];
    param_1[1] = alStack_58[0] + aiStack_64[0];
    if (aiStack_64[0] < 0) {
      auStack_68[0] = 0;
      uVar4 = func_0x0001806e5510(auStack_48,3,&UNK_18076a0c0,0x26d);
      aiStack_64[1] = 2;
      uVar4 = FUN_1806e5700(uVar4,&UNK_18076a340);
      func_0x0001806e5630(auStack_68,uVar4);
      FUN_1806e55d0(auStack_48);
    }
    iVar1 = (int)param_1[3];
    if (0x7fffffff - aiStack_64[0] < iVar1) {
      aiStack_64[0] = iVar1 + -0x7fffffff + aiStack_64[0];
      *(int *)((longlong)param_1 + 0x1c) = aiStack_64[0];
      param_1[1] = param_1[1] - (longlong)aiStack_64[0];
      *(undefined4 *)(param_1 + 3) = 0x7fffffff;
    }
    else {
      *(int *)(param_1 + 3) = iVar1 + aiStack_64[0];
    }
    func_0x0001806f8540(param_1);
  }
  else if (((int)param_1[6] <= (int)param_1[3] - *(int *)((longlong)param_1 + 0x2c)) &&
          ((int)param_1[6] != (int)param_1[5])) {
    FUN_1806f7950(param_1);
  }
code_r0x0001806f8742:
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_88);
  return;
}

