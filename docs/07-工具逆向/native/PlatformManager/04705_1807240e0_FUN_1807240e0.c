
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1807240e0(longlong param_1,longlong *param_2,longlong param_3)

{
  char cVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong lVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined1 auStack_1f8 [32];
  undefined4 uStack_1d8;
  undefined1 uStack_1d0;
  undefined1 auStack_1c8 [8];
  undefined8 *puStack_1c0;
  ulonglong uStack_1b8;
  undefined8 uStack_1b0;
  undefined8 uStack_1a8;
  undefined8 uStack_1a0;
  undefined8 *apuStack_198 [2];
  undefined1 auStack_188 [40];
  undefined1 uStack_160;
  undefined7 uStack_15f;
  undefined8 uStack_150;
  ulonglong uStack_148;
  undefined8 ***apppuStack_140 [2];
  undefined8 uStack_130;
  ulonglong uStack_128;
  undefined8 auStack_120 [3];
  ulonglong uStack_108;
  undefined1 uStack_100;
  undefined7 uStack_ff;
  undefined8 uStack_f0;
  ulonglong uStack_e8;
  undefined *puStack_e0;
  undefined8 uStack_d8;
  undefined *puStack_a8;
  undefined8 uStack_a0;
  undefined8 ***pppuStack_78;
  undefined8 uStack_70;
  ulonglong uStack_48;
  
  uStack_1a0 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_1f8;
  cVar1 = FUN_1807358c0(param_2,&uStack_1a8,&uStack_1b8);
  if (cVar1 != '\0') {
    plVar2 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
    (**(code **)(*plVar2 + 0xb8))(plVar2,apppuStack_140,param_2,uStack_1a8);
    uStack_148 = 0xf;
    uStack_150 = 0;
    uStack_160 = 0;
    cVar1 = FUN_180735990(apppuStack_140,&uStack_160);
    if (cVar1 != '\0') {
      plVar3 = (longlong *)(**(code **)(*param_2 + 0xb0))(param_2,apuStack_198);
      lVar4 = FUN_1806d5dd0(*(undefined8 *)(*(longlong *)(*plVar3 + 0x10) + 0x10),&uStack_160);
      if (lVar4 == 0) {
        auStack_1c8[0] = 0;
        uVar5 = func_0x0001806e5510(&puStack_e0,1,&UNK_180770460,0x621);
        uVar5 = FUN_1806e5700(uVar5,&UNK_180770968);
        uVar5 = FUN_1806e5640(uVar5,apppuStack_140);
        uVar5 = FUN_1806e5700(uVar5,&UNK_180770978);
        func_0x0001806e5630(auStack_1c8,uVar5);
        FUN_1806e55d0(&puStack_e0);
      }
      else {
        FUN_18071a930(auStack_188);
        plVar3 = (longlong *)FUN_18071b550(auStack_188,lVar4);
        puVar6 = (undefined8 *)(**(code **)(*plVar3 + 0x18))(plVar3);
        apuStack_198[0] = puVar6;
        (**(code **)(*plVar2 + 0xb8))(plVar2,&uStack_100,param_2,uStack_1b8);
        cVar1 = func_0x0001806f60b0(puVar6,&uStack_100);
        if (cVar1 == '\0') {
          auStack_1c8[0] = 0;
          uVar5 = func_0x0001806e5510(&puStack_e0,1,&UNK_180770460,0x629);
          uVar5 = FUN_1806e5640(uVar5,apppuStack_140);
          uVar5 = FUN_1806e5700(uVar5,&UNK_180770988);
          func_0x0001806e5630(auStack_1c8,uVar5);
          FUN_1806e55d0(&puStack_e0);
        }
        else {
          puStack_a8 = &UNK_180765904;
          uStack_a0 = 1;
          pppuStack_78 = apppuStack_140;
          if (0xf < uStack_128) {
            pppuStack_78 = apppuStack_140[0];
          }
          uStack_70 = uStack_130;
          puStack_e0 = &UNK_1807699c8;
          uStack_d8 = 1;
          puVar7 = (undefined8 *)FUN_180701950(auStack_120,&puStack_e0,&pppuStack_78,&puStack_a8);
          puVar9 = puVar7 + 2;
          if (0xf < (ulonglong)puVar7[3]) {
            puVar7 = (undefined8 *)*puVar7;
          }
          FUN_180723fb0(param_3,puVar7,*puVar9);
          if (0xf < uStack_108) {
            func_0x000180745cac(auStack_120[0]);
          }
          uStack_1b0 = *(undefined8 *)(param_1 + 0x18);
          puVar9 = *(undefined8 **)(param_1 + 0x20);
          cVar1 = *(char *)((longlong)puVar9[1] + 0x19);
          puStack_1c0 = puVar9;
          puVar7 = (undefined8 *)puVar9[1];
          while (cVar1 == '\0') {
            if ((ulonglong)puVar7[4] < uStack_1b8) {
              puVar8 = (undefined8 *)puVar7[2];
              puVar7 = puStack_1c0;
            }
            else {
              puVar8 = (undefined8 *)*puVar7;
            }
            puStack_1c0 = puVar7;
            puVar7 = puVar8;
            cVar1 = *(char *)((longlong)puVar8 + 0x19);
          }
          if ((puStack_1c0 == puVar9) || (uStack_1b8 < (ulonglong)puStack_1c0[4])) {
            puStack_1c0 = puVar9;
          }
          if (puStack_1c0 == puVar9) {
            puVar9 = &uStack_1b0;
          }
          else {
            puVar9 = puStack_1c0 + 5;
          }
          plVar2 = (longlong *)*puVar9;
          uStack_1d0 = *(undefined1 *)(param_1 + 4);
          uStack_1d8 = 0;
          puVar7 = (undefined8 *)
                   (**(code **)(*plVar2 + 0x60))(plVar2,auStack_120,param_2,0xffffffff);
          puVar9 = puVar7 + 2;
          if (0xf < (ulonglong)puVar7[3]) {
            puVar7 = (undefined8 *)*puVar7;
          }
          FUN_180723fb0(param_3,puVar7,*puVar9);
          if (0xf < uStack_108) {
            func_0x000180745cac(auStack_120[0]);
          }
          FUN_180581e20(param_3 + 0x18,&UNK_1807659a0,2);
          FUN_180723de0(param_1,puVar6,param_3);
          FUN_180723b80(param_3);
          uStack_1d0 = *(undefined1 *)(param_1 + 4);
          uStack_1d8 = 0;
          puVar7 = (undefined8 *)
                   (**(code **)(*plVar2 + 0x68))(plVar2,auStack_120,param_2,0xffffffff);
          puVar9 = puVar7 + 2;
          if (0xf < (ulonglong)puVar7[3]) {
            puVar7 = (undefined8 *)*puVar7;
          }
          FUN_180723fb0(param_3,puVar7,*puVar9);
          if (0xf < uStack_108) {
            func_0x000180745cac(auStack_120[0]);
          }
        }
        if (0xf < uStack_e8) {
          func_0x000180745cac(CONCAT71(uStack_ff,uStack_100));
        }
        uStack_e8 = 0xf;
        uStack_f0 = 0;
        uStack_100 = 0;
        if (puVar6 != (undefined8 *)0x0) {
          (**(code **)*puVar6)(puVar6,1);
        }
        FUN_18071ae40(auStack_188);
      }
    }
    if (0xf < uStack_148) {
      func_0x000180745cac(CONCAT71(uStack_15f,uStack_160));
    }
    uStack_148 = 0xf;
    uStack_150 = 0;
    uStack_160 = 0;
    if (0xf < uStack_128) {
      func_0x000180745cac(apppuStack_140[0]);
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_1f8);
  return;
}

