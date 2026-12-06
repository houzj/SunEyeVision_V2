
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18014b150(longlong param_1,longlong param_2,longlong param_3,uint *param_4,int param_5,
                  longlong param_6,undefined8 param_7)

{
  int *piVar1;
  longlong *plVar2;
  longlong *plVar3;
  uint uVar4;
  uint uVar5;
  uint uVar6;
  int iVar7;
  undefined4 uVar8;
  ulonglong uVar9;
  longlong lVar10;
  ulonglong uVar11;
  longlong lVar12;
  undefined1 auStack_318 [32];
  longlong lStack_2f8;
  undefined4 uStack_2f0;
  uint auStack_2e8 [2];
  ulonglong uStack_2e0;
  undefined1 auStack_2d8 [640];
  ulonglong uStack_58;
  
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_318;
  uVar11 = 0;
  if (param_5 != 1) {
    if ((param_5 == 0) && (param_6 != 0)) {
code_r0x00018014b1bf:
      if ((*(int *)(param_6 + 0x18) == 0xc) &&
         (((*(uint *)(param_6 + 0x38) & 0x200) != 0 || ((*(uint *)(param_6 + 0x38) & 0x1000) != 0)))
         ) goto code_r0x00018014b1d7;
    }
    FUN_180148670(param_1,0x21);
    goto code_r0x00018014b520;
  }
  if (param_6 != 0) goto code_r0x00018014b1bf;
code_r0x00018014b1d7:
  *(undefined8 *)(param_2 + 0x88) = 0xffffffffffffffff;
  *(longlong *)(param_2 + 0x60) = param_3;
  *(undefined8 *)(param_2 + 0x50) = param_7;
  *(undefined4 *)(param_2 + 8) = 3;
  *(undefined4 *)(param_2 + 0x68) = 0;
  *(undefined8 *)(param_2 + 0x80) = 0;
  *(undefined8 *)(param_2 + 0x20) = 0;
  func_0x000180746610((undefined8 *)(param_2 + 0x20),0,0x20);
  if (*(int *)(param_3 + 0xd8) == 0) {
code_r0x00018014b3b9:
    lVar12 = (longlong)param_5;
    if ((*(uint *)(param_3 + 0x38) & 0x1000000) == 0) {
      lStack_2f8 = param_2 + 0x20;
      iVar7 = WriteFile(*(undefined8 *)(param_3 + 0xe0),*(undefined8 *)(param_4 + 2),*param_4,0);
      if (iVar7 == 0) {
        iVar7 = GetLastError();
        if (iVar7 != 0x3e5) goto code_r0x00018014b32a;
        if (0 < lVar12) {
          do {
            uVar4 = *param_4;
            param_4 = param_4 + 4;
            uVar11 = uVar11 + uVar4;
            lVar12 = lVar12 + -1;
          } while (lVar12 != 0);
        }
        *(ulonglong *)(param_2 + 0x40) = uVar11;
        *(longlong *)(param_3 + 0x40) = *(longlong *)(param_3 + 0x40) + uVar11;
      }
      else {
        *(undefined8 *)(param_2 + 0x40) = 0;
      }
      if ((*(uint *)(param_3 + 0x38) & 0x100000) != 0) {
        lVar12 = CreateEventA(0,0,0,0);
        *(longlong *)(param_2 + 0x80) = lVar12;
        if (lVar12 == 0) {
          uVar8 = GetLastError();
          FUN_180149034(uVar8,&UNK_1807c48f0);
        }
        uStack_2f0 = 4;
        lStack_2f8 = CONCAT44(lStack_2f8._4_4_,0xffffffff);
        iVar7 = RegisterWaitForSingleObject
                          (param_2 + 0x88,*(undefined8 *)(param_2 + 0x38),FUN_18014b06c,param_2);
        if (iVar7 == 0) goto code_r0x00018014b32a;
      }
    }
    else {
      uVar4 = param_4[1];
      uVar5 = param_4[2];
      uVar6 = param_4[3];
      *(uint *)(param_2 + 0x70) = *param_4;
      *(uint *)(param_2 + 0x74) = uVar4;
      *(uint *)(param_2 + 0x78) = uVar5;
      *(uint *)(param_2 + 0x7c) = uVar6;
      func_0x00018014b0ac(param_3,param_2);
      if (*(int *)(param_3 + 200) == 0) {
        FUN_18014b10c();
      }
      if (0 < lVar12) {
        do {
          uVar4 = *param_4;
          param_4 = param_4 + 4;
          uVar11 = uVar11 + uVar4;
          lVar12 = lVar12 + -1;
        } while (lVar12 != 0);
      }
      *(ulonglong *)(param_2 + 0x40) = uVar11;
      *(longlong *)(param_3 + 0x40) = *(longlong *)(param_3 + 0x40) + uVar11;
    }
    iVar7 = *(int *)(param_3 + 100);
    *(int *)(param_3 + 100) = iVar7 + 1;
    if (((iVar7 == 0) && (uVar4 = *(uint *)(param_3 + 0x38), (uVar4 & 0x40) == 0)) &&
       (*(uint *)(param_3 + 0x38) = uVar4 | 0x40, (uVar4 & 0x20) != 0)) {
      piVar1 = (int *)(*(longlong *)(param_3 + 0x10) + 0x10);
      *piVar1 = *piVar1 + 1;
    }
    plVar2 = (longlong *)(param_1 + 0x28);
    plVar3 = (longlong *)(param_2 + 0x10);
    lVar12 = *plVar2;
    *plVar3 = lVar12;
    *(longlong **)(lVar12 + 8) = plVar3;
    *(longlong **)(param_2 + 0x18) = plVar2;
    *plVar2 = (longlong)plVar3;
    *(int *)(param_3 + 0x60) = *(int *)(param_3 + 0x60) + 1;
    *(int *)(param_3 + 200) = *(int *)(param_3 + 200) + 1;
  }
  else {
    auStack_2e8[0] = 0;
    uVar9 = uVar11;
    uVar4 = auStack_2e8[0];
    if (param_6 != 0) {
      iVar7 = FUN_18014ee64(param_6,*(undefined4 *)(param_3 + 0x188),auStack_2d8);
      if (iVar7 != 0) goto code_r0x00018014b520;
      uVar9 = (ulonglong)(auStack_2e8[0] | 2);
      uVar4 = auStack_2e8[0] | 2;
      if ((*(uint *)(param_6 + 0x38) & 0x1000) != 0) {
        uVar9 = (ulonglong)(auStack_2e8[0] | 6);
        uVar4 = auStack_2e8[0] | 6;
      }
    }
    auStack_2e8[0] = uVar4;
    if (param_5 == 1) {
      uStack_2e0 = (ulonglong)*param_4;
      auStack_2e8[0] = (uint)uVar9 | 1;
      uVar9 = (ulonglong)auStack_2e8[0];
    }
    lVar12 = param_2;
    if ((uVar9 & 1) != 0) {
      if (*(int *)(param_3 + 0x100) == 3) {
        lVar12 = func_0x000180746094(0x90);
        if (lVar12 == 0) {
          FUN_180149034(0xe,&UNK_1807c4840);
        }
      }
      else {
        lVar12 = param_3 + 0xf8;
      }
      *(undefined8 *)(lVar12 + 0x20) = 0;
      *(undefined4 *)(lVar12 + 8) = 3;
      *(longlong *)(lVar12 + 0x60) = param_3;
      *(undefined8 *)(lVar12 + 0x50) = 0;
      *(undefined4 *)(lVar12 + 0x68) = 1;
    }
    func_0x000180746610(lVar12 + 0x20,0,0x20);
    lStack_2f8 = lVar12 + 0x20;
    iVar7 = WriteFile(*(undefined8 *)(param_3 + 0xe0),auStack_2e8,
                      (-(uint)((auStack_2e8[0] & 2) != 0) & 0x278) + 0x10,0);
    if (iVar7 != 0) {
      *(undefined8 *)(lVar12 + 0x40) = 0;
code_r0x00018014b362:
      iVar7 = *(int *)(param_3 + 100);
      *(int *)(param_3 + 100) = iVar7 + 1;
      if (((iVar7 == 0) && (uVar4 = *(uint *)(param_3 + 0x38), (uVar4 & 0x40) == 0)) &&
         (*(uint *)(param_3 + 0x38) = uVar4 | 0x40, (uVar4 & 0x20) != 0)) {
        piVar1 = (int *)(*(longlong *)(param_3 + 0x10) + 0x10);
        *piVar1 = *piVar1 + 1;
      }
      plVar2 = (longlong *)(param_1 + 0x28);
      plVar3 = (longlong *)(lVar12 + 0x10);
      lVar10 = *plVar2;
      *plVar3 = lVar10;
      *(longlong **)(lVar10 + 8) = plVar3;
      *(longlong **)(lVar12 + 0x18) = plVar2;
      *plVar2 = (longlong)plVar3;
      *(int *)(param_3 + 0x60) = *(int *)(param_3 + 0x60) + 1;
      *(int *)(param_3 + 200) = *(int *)(param_3 + 200) + 1;
      if ((auStack_2e8[0] & 1) == 0) goto code_r0x00018014b520;
      goto code_r0x00018014b3b9;
    }
    iVar7 = GetLastError();
    if (iVar7 == 0x3e5) {
      lVar10 = (ulonglong)(-(uint)((auStack_2e8[0] & 2) != 0) & 0x278) + 0x10;
      *(longlong *)(lVar12 + 0x40) = lVar10;
      *(longlong *)(param_3 + 0x40) = *(longlong *)(param_3 + 0x40) + lVar10;
      goto code_r0x00018014b362;
    }
code_r0x00018014b32a:
    uVar8 = GetLastError();
    FUN_180148494(param_1,uVar8);
  }
code_r0x00018014b520:
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_318);
  return;
}

