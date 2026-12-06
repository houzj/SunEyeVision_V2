
undefined4 VM_M_BatchAddModuleNode(longlong param_1,int param_2)

{
  undefined1 auVar1 [16];
  undefined8 uVar2;
  undefined4 uVar3;
  __uint64 _Var4;
  void *pvVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  ulonglong uVar8;
  longlong lVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  
                    /* 0x13a700  26  VM_M_BatchAddModuleNode */
  uVar8 = (ulonglong)param_2;
  if ((param_1 == 0) || (param_2 < 1)) {
    uVar3 = 0xe0000001;
  }
  else {
    auVar1._8_8_ = 0;
    auVar1._0_8_ = uVar8;
    _Var4 = SUB168(ZEXT816(0x570) * auVar1,0);
    if (SUB168(ZEXT816(0x570) * auVar1,8) != 0) {
      _Var4 = 0xffffffffffffffff;
    }
    pvVar5 = operator_new(_Var4);
    if (0 < param_2) {
      puVar10 = (undefined8 *)((longlong)pvVar5 + 8);
      puVar11 = (undefined8 *)(param_1 + 8);
      do {
        *(undefined4 *)(puVar10 + -1) = *(undefined4 *)(puVar11 + -1);
        *(undefined4 *)((longlong)puVar10 + -4) = *(undefined4 *)((longlong)puVar11 + -4);
        uVar2 = puVar11[1];
        *puVar10 = *puVar11;
        puVar10[1] = uVar2;
        uVar2 = puVar11[3];
        puVar10[2] = puVar11[2];
        puVar10[3] = uVar2;
        uVar2 = puVar11[5];
        puVar10[4] = puVar11[4];
        puVar10[5] = uVar2;
        uVar2 = puVar11[7];
        puVar10[6] = puVar11[6];
        puVar10[7] = uVar2;
        uVar2 = puVar11[9];
        puVar10[0xd] = puVar11[8];
        puVar10[0xe] = uVar2;
        uVar2 = puVar11[0xb];
        puVar10[0xf] = puVar11[10];
        puVar10[0x10] = uVar2;
        uVar2 = puVar11[0xd];
        puVar10[0x11] = puVar11[0xc];
        puVar10[0x12] = uVar2;
        uVar2 = puVar11[0xf];
        puVar10[0x13] = puVar11[0xe];
        puVar10[0x14] = uVar2;
        uVar2 = puVar11[0x11];
        puVar10[8] = puVar11[0x10];
        puVar10[9] = uVar2;
        uVar2 = puVar11[0x13];
        puVar10[10] = puVar11[0x12];
        puVar10[0xb] = uVar2;
        puVar10[0xc] = puVar11[0x14];
        puVar6 = puVar11 + 0x50;
        lVar9 = 2;
        puVar7 = puVar10 + 0x6d;
        do {
          uVar2 = puVar6[1];
          *puVar7 = *puVar6;
          puVar7[1] = uVar2;
          uVar2 = puVar6[3];
          puVar7[2] = puVar6[2];
          puVar7[3] = uVar2;
          uVar2 = puVar6[5];
          puVar7[4] = puVar6[4];
          puVar7[5] = uVar2;
          uVar2 = puVar6[7];
          puVar7[6] = puVar6[6];
          puVar7[7] = uVar2;
          uVar2 = puVar6[9];
          puVar7[8] = puVar6[8];
          puVar7[9] = uVar2;
          uVar2 = puVar6[0xb];
          puVar7[10] = puVar6[10];
          puVar7[0xb] = uVar2;
          uVar2 = puVar6[0xd];
          puVar7[0xc] = puVar6[0xc];
          puVar7[0xd] = uVar2;
          uVar2 = puVar6[0xf];
          puVar7[0xe] = puVar6[0xe];
          puVar7[0xf] = uVar2;
          puVar6 = puVar6 + 0x10;
          lVar9 = lVar9 + -1;
          puVar7 = puVar7 + 0x10;
        } while (lVar9 != 0);
        puVar11 = puVar11 + 0x91;
        puVar10 = puVar10 + 0xae;
        uVar8 = uVar8 - 1;
      } while (uVar8 != 0);
    }
    uVar3 = VM_M_BatchAddModuleNodeEx(pvVar5,param_2);
    operator_delete__(pvVar5);
  }
  return uVar3;
}

