
undefined8 * FUN_180742fb0(undefined8 *param_1)

{
  undefined4 *puVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  int iVar4;
  longlong lVar5;
  undefined1 (*pauVar6) [16];
  undefined8 uVar7;
  undefined8 uVar8;
  undefined8 uVar9;
  undefined4 uVar10;
  undefined4 uVar11;
  undefined4 uVar12;
  uint uStack_3c;
  undefined1 aauStack_38 [2] [16];
  
  puVar1 = puRam0000000180878b48;
  if (puRam0000000180878b48 != (undefined4 *)0x0) {
    uVar2 = GetLastError();
    lVar5 = TlsGetValue(*puVar1);
    SetLastError(uVar2);
    if (lVar5 != 0) {
      uVar2 = *(undefined4 *)(lVar5 + 0x10);
      uVar10 = *(undefined4 *)(lVar5 + 0x14);
      uVar11 = *(undefined4 *)(lVar5 + 0x18);
      uVar12 = *(undefined4 *)(lVar5 + 0x1c);
      goto code_r0x0001807430c4;
    }
  }
  pauVar6 = (undefined1 (*) [16])FUN_180744870(aauStack_38);
  aauStack_38[0] = *pauVar6;
  uVar2 = aauStack_38[0]._0_4_;
  uVar10 = aauStack_38[0]._4_4_;
  uVar11 = aauStack_38[0]._8_4_;
  uVar12 = aauStack_38[0]._12_4_;
  lVar5 = aauStack_38[0]._0_8_;
  if (lVar5 != 0) {
    *(uint *)(lVar5 + 0x194) = *(uint *)(lVar5 + 0x194) | 1;
    *(undefined4 *)(lVar5 + 0x184) = 1;
    uVar3 = GetCurrentThreadId();
    *(undefined4 *)(lVar5 + 0x198) = uVar3;
    uVar7 = GetCurrentProcess();
    uVar8 = GetCurrentThread();
    uVar9 = GetCurrentProcess();
    iVar4 = DuplicateHandle(uVar9,uVar8,uVar7,lVar5 + 8,0,0,2);
    if (iVar4 == 0) {
      FUN_180745200(aauStack_38);
      *param_1 = 0;
      param_1[1] = (ulonglong)uStack_3c << 0x20;
      return param_1;
    }
    uVar3 = GetThreadPriority(*(undefined8 *)(lVar5 + 8));
    *(undefined4 *)(lVar5 + 0x188) = uVar3;
    FUN_1807430f0(puRam0000000180878b48,lVar5);
  }
code_r0x0001807430c4:
  *(undefined4 *)param_1 = uVar2;
  *(undefined4 *)((longlong)param_1 + 4) = uVar10;
  *(undefined4 *)(param_1 + 1) = uVar11;
  *(undefined4 *)((longlong)param_1 + 0xc) = uVar12;
  return param_1;
}

