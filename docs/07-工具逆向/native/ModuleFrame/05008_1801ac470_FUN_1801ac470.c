
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801ac470(longlong param_1)

{
  int iVar1;
  longlong lVar2;
  undefined1 uVar3;
  undefined1 uVar4;
  undefined4 uVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  ulonglong uVar8;
  longlong lVar9;
  undefined8 *puVar10;
  undefined8 uVar11;
  undefined8 uVar12;
  longlong *plVar13;
  int *piVar14;
  longlong lVar15;
  undefined8 *puVar16;
  bool bVar17;
  undefined1 auStack_1d8 [32];
  undefined1 local_1b8 [8];
  ulonglong local_1b0;
  int local_1a8 [2];
  longlong local_1a0 [4];
  undefined8 *local_180;
  undefined8 local_178;
  undefined8 uStack_170;
  undefined8 local_168;
  undefined8 uStack_160;
  undefined8 local_158;
  int local_150 [2];
  undefined8 local_148;
  undefined8 uStack_130;
  undefined8 local_128;
  undefined1 local_120 [16];
  undefined1 local_110 [24];
  undefined8 local_f8;
  undefined8 local_f0;
  int local_d8;
  int iStack_d4;
  int iStack_d0;
  int iStack_cc;
  int local_c8;
  int iStack_c4;
  int iStack_c0;
  int iStack_bc;
  undefined1 local_b0;
  undefined7 uStack_af;
  undefined8 local_a0;
  ulonglong local_98;
  undefined1 local_90;
  undefined7 uStack_8f;
  undefined8 local_80;
  ulonglong local_78;
  int local_70 [2];
  undefined8 local_68;
  undefined8 uStack_60;
  undefined8 local_58;
  undefined8 uStack_50;
  undefined8 local_48;
  ulonglong local_38;
  
  local_158 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_1d8;
  puVar16 = (undefined8 *)0x0;
  local_1b0 = local_1b0 & 0xffffffff00000000;
  plVar6 = (longlong *)(**(code **)(**(longlong **)(param_1 + 0x50) + 0xa8))();
  local_78 = 0xf;
  local_80 = 0;
  local_90 = 0;
  FUN_180006300(&local_90,&DAT_1802094e8,3);
  puVar7 = (undefined8 *)
           (**(code **)(**(longlong **)(param_1 + 0x50) + 0xb0))
                     (*(longlong **)(param_1 + 0x50),local_110);
  uVar8 = FUN_1801837b0(*puVar7,&local_90);
  local_1b0 = uVar8;
  if (0xf < local_78) {
    operator_delete((void *)CONCAT71(uStack_8f,local_90));
  }
  local_78 = 0xf;
  local_80 = 0;
  local_90 = 0;
  local_98 = 0xf;
  local_a0 = 0;
  local_b0 = 0;
  FUN_180006300(&local_b0,"value",5);
  puVar7 = (undefined8 *)
           (**(code **)(**(longlong **)(param_1 + 0x50) + 0xb0))
                     (*(longlong **)(param_1 + 0x50),local_120);
  lVar9 = FUN_1801837b0(*puVar7,&local_b0);
  if (0xf < local_98) {
    operator_delete((void *)CONCAT71(uStack_af,local_b0));
  }
  local_98 = 0xf;
  local_a0 = 0;
  local_b0 = 0;
  if (*(longlong *)(param_1 + 0x10) == 0) {
    if (*(longlong *)(param_1 + 8) == 0) {
      puVar10 = operator_new(0x18);
      puVar7 = puVar16;
      if (puVar10 != (undefined8 *)0x0) {
        *puVar10 = 0;
        puVar10[1] = 0;
        puVar10[2] = 0;
        puVar7 = puVar10;
      }
    }
    else {
      puVar7 = (undefined8 *)FUN_1801a7700(*(longlong *)(param_1 + 8),0);
    }
    *(undefined8 **)(param_1 + 0x10) = puVar7;
  }
  lVar15 = *(longlong *)(param_1 + 0x10);
  iVar1 = *(int *)(lVar15 + 8);
  if (0 < iVar1) {
    lVar2 = *(longlong *)(lVar15 + 0x10);
    do {
      (**(code **)(**(longlong **)(lVar2 + 8 + (longlong)puVar16 * 8) + 0x30))();
      puVar16 = (undefined8 *)((longlong)puVar16 + 1);
    } while ((longlong)puVar16 < (longlong)iVar1);
    *(undefined4 *)(lVar15 + 8) = 0;
    uVar8 = local_1b0;
  }
  FUN_1801ad520(param_1 + 0x38,local_1a8);
  uVar3 = local_1b8[0];
  do {
    if (*(char *)(param_1 + 0x44) == '\0') {
      local_178 = 0;
      uStack_170 = local_f8;
      local_168 = local_f0;
      uStack_160 = 0;
      local_70[0] = 2;
      local_68 = 0;
      uStack_60 = local_f8;
      local_58 = local_f0;
      uStack_50 = 0;
      local_48 = 0;
      piVar14 = local_70;
    }
    else {
      local_150[0] = 1;
      local_148 = 0;
      uStack_130 = 0;
      local_128 = **(undefined8 **)(param_1 + 0x48);
      piVar14 = local_150;
    }
    local_d8 = (int)*(longlong *)(piVar14 + 2);
    iStack_d4 = piVar14[3];
    iStack_d0 = piVar14[4];
    iStack_cc = piVar14[5];
    local_c8 = piVar14[6];
    iStack_c4 = piVar14[7];
    iStack_c0 = piVar14[8];
    iStack_bc = piVar14[9];
    if (local_1a8[0] == *piVar14) {
      if (local_1a8[0] == 0) {
        return;
      }
      if (local_1a8[0] == 1) {
        bVar17 = local_180 == *(undefined8 **)(piVar14 + 10);
      }
      else {
        bVar17 = local_1a0[0] == *(longlong *)(piVar14 + 2);
      }
      if (bVar17) {
        return;
      }
    }
    uVar11 = (**(code **)(**(longlong **)(param_1 + 0x50) + 0x18))();
    FUN_180168210(*(undefined8 *)(param_1 + 0x10),uVar11,uVar3);
    if (local_1a8[0] == 1) {
      uVar12 = local_180[4];
    }
    else {
      uVar12 = *(undefined8 *)(local_1a0[0] + 0x10);
    }
    switch(*(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(uVar8 + 0x3c) * 4)) {
    case 1:
      lVar15 = *plVar6;
      uVar5 = FUN_1801a9cd0();
      (**(code **)(lVar15 + 0xe0))(plVar6,uVar11,local_1b0,uVar5);
      break;
    case 2:
      lVar15 = *plVar6;
      uVar12 = FUN_1801a9f30();
      (**(code **)(lVar15 + 0xe8))(plVar6,uVar11,local_1b0,uVar12);
      break;
    case 3:
      lVar15 = *plVar6;
      uVar5 = FUN_1801aa5e0();
      (**(code **)(lVar15 + 0xf0))(plVar6,uVar11,local_1b0,uVar5);
      break;
    case 4:
      lVar15 = *plVar6;
      uVar12 = FUN_1801aa840();
      (**(code **)(lVar15 + 0xf8))(plVar6,uVar11,local_1b0,uVar12);
      break;
    case 5:
    case 6:
    case 8:
    case 10:
      local_1b8[0] = 0;
      uVar12 = FUN_180193b80(local_70,3,
                             "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\map_field.cc",
                             0x134);
      uVar12 = FUN_180193d70(uVar12,"Can\'t get here.");
      FUN_180193ca0(local_1b8,uVar12);
      FUN_180193c40(local_70);
      break;
    case 7:
      lVar15 = *plVar6;
      uVar4 = FUN_1801a96e0();
      (**(code **)(lVar15 + 0x110))(plVar6,uVar11,local_1b0,uVar4);
      break;
    case 9:
      lVar15 = *plVar6;
      uVar12 = FUN_1801aa380(uVar12);
      (**(code **)(lVar15 + 0x118))(plVar6,uVar11,local_1b0,uVar12);
    }
    if (local_1a8[0] == 1) {
      lVar15 = local_180[4];
    }
    else {
      lVar15 = *(longlong *)(local_1a0[0] + 0x10);
    }
    switch(*(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(lVar9 + 0x3c) * 4)) {
    case 1:
      lVar15 = *plVar6;
      FUN_1801a9e00();
      (**(code **)(lVar15 + 0xe0))(plVar6,uVar11,lVar9);
      break;
    case 2:
      lVar15 = *plVar6;
      FUN_1801aa060();
      (**(code **)(lVar15 + 0xe8))(plVar6,uVar11,lVar9);
      break;
    case 3:
      lVar15 = *plVar6;
      FUN_1801aa710();
      (**(code **)(lVar15 + 0xf0))(plVar6,uVar11,lVar9);
      break;
    case 4:
      lVar15 = *plVar6;
      FUN_1801aa970();
      (**(code **)(lVar15 + 0xf8))(plVar6,uVar11,lVar9);
      break;
    case 5:
      lVar15 = *plVar6;
      uVar5 = FUN_1801a9940();
      (**(code **)(lVar15 + 0x108))(plVar6,uVar11,lVar9,uVar5);
      break;
    case 6:
      lVar15 = *plVar6;
      uVar5 = FUN_1801a9ba0();
      (**(code **)(lVar15 + 0x100))(plVar6,uVar11,lVar9,uVar5);
      break;
    case 7:
      lVar15 = *plVar6;
      FUN_1801a9810();
      (**(code **)(lVar15 + 0x110))(plVar6,uVar11,lVar9);
      break;
    case 8:
      lVar15 = *plVar6;
      FUN_1801a9a70();
      (**(code **)(lVar15 + 0x128))(plVar6,uVar11,lVar9);
      break;
    case 9:
      lVar15 = *plVar6;
      FUN_1801aa4b0();
      (**(code **)(lVar15 + 0x118))(plVar6,uVar11,lVar9);
      break;
    case 10:
      uVar12 = FUN_1801aa1f0(lVar15 + 0x10);
      plVar13 = (longlong *)(**(code **)(*plVar6 + 0x130))(plVar6,uVar11,lVar9,0);
      (**(code **)(*plVar13 + 0x80))(plVar13,uVar12);
    }
    if (local_1a8[0] == 1) {
      local_180 = (undefined8 *)*local_180;
      uVar8 = local_1b0;
    }
    else {
      FUN_1801a89c0(local_1a0);
      uVar8 = local_1b0;
    }
  } while( true );
}

