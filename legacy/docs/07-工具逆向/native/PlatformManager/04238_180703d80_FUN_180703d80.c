
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180703d80(undefined8 param_1,longlong param_2,undefined4 *param_3)

{
  code *pcVar1;
  char cVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  undefined8 ***pppuVar5;
  undefined8 *puVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  uint uVar9;
  ulonglong uVar10;
  bool bVar11;
  undefined1 auStack_128 [32];
  undefined1 auStack_108 [16];
  undefined4 uStack_f8;
  undefined4 uStack_f4;
  undefined4 uStack_f0;
  undefined4 uStack_ec;
  undefined4 uStack_e8;
  undefined8 uStack_e0;
  undefined8 **appuStack_d8 [2];
  ulonglong uStack_c8;
  ulonglong uStack_c0;
  undefined1 uStack_b8;
  undefined7 uStack_b7;
  undefined8 uStack_a8;
  ulonglong uStack_a0;
  undefined1 uStack_98;
  undefined7 uStack_97;
  undefined8 uStack_88;
  ulonglong uStack_80;
  undefined8 auStack_78 [3];
  ulonglong uStack_60;
  ulonglong uStack_40;
  
  uStack_e0 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_128;
  uVar8 = 0;
  uStack_e8 = 0;
  cVar2 = FUN_180702230(param_1,*(undefined8 *)(param_2 + 0x18));
  if (cVar2 == '\0') {
    auStack_108[0] = 0;
    uVar3 = func_0x0001806e5510(auStack_78,2,&UNK_18076b9f0,0x39);
    uVar4 = *(undefined8 *)(param_2 + 0x18);
    uVar3 = FUN_1806e5700(uVar3,&UNK_18076ba90);
    uVar4 = FUN_1806e5640(uVar3,uVar4);
    func_0x0001806e5630(auStack_108,uVar4);
    FUN_1806e55d0(auStack_78);
  }
  else {
    bVar11 = (*(uint *)(param_2 + 0x10) >> 1 & 1) == 0;
    if (bVar11) {
      uStack_80 = 0xf;
      uStack_88 = 0;
      uStack_98 = 0;
      puVar6 = (undefined8 *)&uStack_98;
    }
    else {
      uStack_a0 = 0xf;
      uStack_a8 = 0;
      uStack_b8 = 0;
      FUN_180577f30(&uStack_b8,*(undefined8 *)(param_2 + 0x20),0,0xffffffffffffffff);
      puVar6 = (undefined8 *)&uStack_b8;
    }
    uStack_c0 = 0xf;
    uStack_c8 = 0;
    appuStack_d8[0] = (undefined8 **)((ulonglong)appuStack_d8[0] & 0xffffffffffffff00);
    if ((ulonglong)puVar6[3] < 0x10) {
      if (puVar6[2] != -1) {
        memmove(appuStack_d8,puVar6);
      }
    }
    else {
      appuStack_d8[0] = (undefined8 **)*puVar6;
      *puVar6 = 0;
    }
    uStack_c8 = puVar6[2];
    uStack_c0 = puVar6[3];
    puVar6[3] = 0xf;
    puVar6[2] = 0;
    *(undefined1 *)puVar6 = 0;
    if (bVar11) {
      if (0xf < uStack_80) {
        func_0x000180745cac(CONCAT71(uStack_97,uStack_98));
      }
      uStack_80 = 0xf;
      uStack_88 = 0;
      uStack_98 = 0;
    }
    if (!bVar11) {
      if (0xf < uStack_a0) {
        func_0x000180745cac(CONCAT71(uStack_b7,uStack_b8));
      }
      uStack_a0 = 0xf;
      uStack_a8 = 0;
      uStack_b8 = 0;
    }
    if (uStack_c8 != 0) {
      if (-uStack_c8 - 1 < 2) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
        pcVar1 = (code *)swi(3);
        (*pcVar1)();
        return;
      }
      uVar7 = uStack_c8 + 1;
      if (uVar7 == 0xffffffffffffffff) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
        pcVar1 = (code *)swi(3);
        (*pcVar1)();
        return;
      }
      if (uStack_c0 < uVar7) {
        FUN_180578230(appuStack_d8,uVar7,uStack_c8);
      }
      else if (uVar7 == 0) {
        uStack_c8 = 0;
        pppuVar5 = appuStack_d8;
        if (0xf < uStack_c0) {
          pppuVar5 = (undefined8 ***)appuStack_d8[0];
        }
        *(undefined1 *)pppuVar5 = 0;
      }
      if (uVar7 != 0) {
        pppuVar5 = appuStack_d8;
        if (0xf < uStack_c0) {
          pppuVar5 = (undefined8 ***)appuStack_d8[0];
        }
        *(undefined1 *)((longlong)pppuVar5 + uStack_c8) = 0x2e;
        pppuVar5 = appuStack_d8;
        if (0xf < uStack_c0) {
          pppuVar5 = (undefined8 ***)appuStack_d8[0];
        }
        uStack_c8 = uVar7;
        *(undefined1 *)(uVar7 + (longlong)pppuVar5) = 0;
      }
    }
    uVar7 = uVar8;
    uVar10 = uVar8;
    if (0 < *(int *)(param_2 + 0x68)) {
      do {
        uStack_f8 = *param_3;
        uStack_f4 = param_3[1];
        uStack_f0 = param_3[2];
        uStack_ec = param_3[3];
        uVar4 = FUN_1805a1f70(auStack_78,appuStack_d8,
                              *(undefined8 *)
                               (*(longlong *)(*(longlong *)(param_2 + 0x70) + 8 + uVar7) + 0x18));
        cVar2 = FUN_180704330(param_1,uVar4,&uStack_f8);
        if (0xf < uStack_60) {
          func_0x000180745cac(auStack_78[0]);
        }
        if (cVar2 == '\0') goto code_r0x00018070420b;
        uStack_f8 = *param_3;
        uStack_f4 = param_3[1];
        uStack_f0 = param_3[2];
        uStack_ec = param_3[3];
        cVar2 = FUN_180704250(param_1,*(undefined8 *)(*(longlong *)(param_2 + 0x70) + 8 + uVar7),
                              &uStack_f8);
        if (cVar2 == '\0') goto code_r0x00018070420b;
        uVar9 = (int)uVar10 + 1;
        uVar7 = uVar7 + 8;
        uVar10 = (ulonglong)uVar9;
      } while ((int)uVar9 < *(int *)(param_2 + 0x68));
    }
    uVar7 = uVar8;
    uVar10 = uVar8;
    if (0 < *(int *)(param_2 + 0x80)) {
      do {
        uStack_f8 = *param_3;
        uStack_f4 = param_3[1];
        uStack_f0 = param_3[2];
        uStack_ec = param_3[3];
        uVar4 = FUN_1805a1f70(auStack_78,appuStack_d8,
                              *(undefined8 *)
                               (*(longlong *)(uVar10 + 8 + *(longlong *)(param_2 + 0x88)) + 0x18));
        cVar2 = FUN_180704330(param_1,uVar4,&uStack_f8);
        if (0xf < uStack_60) {
          func_0x000180745cac(auStack_78[0]);
        }
        if (cVar2 == '\0') goto code_r0x00018070420b;
        uVar9 = (int)uVar7 + 1;
        uVar7 = (ulonglong)uVar9;
        uVar10 = uVar10 + 8;
      } while ((int)uVar9 < *(int *)(param_2 + 0x80));
    }
    uVar7 = uVar8;
    uVar10 = uVar8;
    if (0 < *(int *)(param_2 + 0xb0)) {
      do {
        uStack_f8 = *param_3;
        uStack_f4 = param_3[1];
        uStack_f0 = param_3[2];
        uStack_ec = param_3[3];
        uVar4 = FUN_1805a1f70(auStack_78,appuStack_d8,
                              *(undefined8 *)
                               (*(longlong *)(*(longlong *)(param_2 + 0xb8) + 8 + uVar7) + 0x18));
        cVar2 = FUN_180704330(param_1,uVar4,&uStack_f8);
        if (0xf < uStack_60) {
          func_0x000180745cac(auStack_78[0]);
        }
        if (cVar2 == '\0') goto code_r0x00018070420b;
        uStack_f8 = *param_3;
        uStack_f4 = param_3[1];
        uStack_f0 = param_3[2];
        uStack_ec = param_3[3];
        cVar2 = FUN_180703be0(param_1,*(undefined8 *)(*(longlong *)(param_2 + 0xb8) + 8 + uVar7),
                              &uStack_f8);
        if (cVar2 == '\0') goto code_r0x00018070420b;
        uVar9 = (int)uVar10 + 1;
        uVar7 = uVar7 + 8;
        uVar10 = (ulonglong)uVar9;
      } while ((int)uVar9 < *(int *)(param_2 + 0xb0));
    }
    uVar7 = uVar8;
    if (0 < *(int *)(param_2 + 0x98)) {
      do {
        uStack_f8 = *param_3;
        uStack_f4 = param_3[1];
        uStack_f0 = param_3[2];
        uStack_ec = param_3[3];
        uVar4 = FUN_1805a1f70(auStack_78,appuStack_d8,
                              *(undefined8 *)
                               (*(longlong *)(uVar8 + 8 + *(longlong *)(param_2 + 0xa0)) + 0x18));
        cVar2 = FUN_180704330(param_1,uVar4,&uStack_f8);
        if (0xf < uStack_60) {
          func_0x000180745cac(auStack_78[0]);
        }
        if (cVar2 == '\0') break;
        uVar9 = (int)uVar7 + 1;
        uVar8 = uVar8 + 8;
        uVar7 = (ulonglong)uVar9;
      } while ((int)uVar9 < *(int *)(param_2 + 0x98));
    }
code_r0x00018070420b:
    if (0xf < uStack_c0) {
      func_0x000180745cac(appuStack_d8[0]);
    }
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_128);
  return;
}

