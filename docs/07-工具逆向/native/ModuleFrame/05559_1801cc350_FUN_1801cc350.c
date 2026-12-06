
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 *
FUN_1801cc350(undefined8 *param_1,longlong param_2,undefined8 *param_3,longlong param_4)

{
  longlong *plVar1;
  longlong lVar2;
  ulonglong uVar3;
  byte bVar4;
  byte bVar5;
  int iVar6;
  int iVar7;
  uint uVar8;
  uint uVar9;
  longlong lVar10;
  longlong *plVar11;
  longlong lVar12;
  longlong lVar13;
  ulonglong uVar14;
  ulonglong uVar15;
  undefined8 uVar16;
  undefined1 *_Buf1;
  undefined1 *_Buf2;
  ulonglong _Size;
  undefined1 *puVar17;
  bool bVar18;
  undefined1 auStack_108 [32];
  undefined1 local_e8 [8];
  undefined8 *local_e0;
  undefined8 local_d8;
  undefined1 local_d0;
  undefined7 uStack_cf;
  ulonglong local_c0;
  ulonglong local_b8;
  undefined1 local_b0;
  undefined7 uStack_af;
  ulonglong local_a0;
  ulonglong local_98;
  undefined1 local_90 [56];
  ulonglong local_58;
  
  local_d8 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_108;
  lVar10 = param_2 - (longlong)param_1 >> 3;
  local_e0 = param_3;
  do {
    do {
      lVar2 = lVar10;
      if (lVar2 < 1) {
        return param_1;
      }
      lVar10 = lVar2 / 2;
      uVar16 = *local_e0;
      plVar1 = (longlong *)param_1[lVar10];
      plVar11 = (longlong *)(**(code **)(*plVar1 + 0xa8))(plVar1);
      switch(*(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(param_4 + 0x3c) * 4)) {
      case 1:
        iVar6 = (**(code **)(*plVar11 + 0x80))(plVar11,plVar1,param_4);
        iVar7 = (**(code **)(*plVar11 + 0x80))(plVar11,uVar16,param_4);
        bVar18 = iVar6 < iVar7;
        break;
      case 2:
        lVar12 = (**(code **)(*plVar11 + 0x88))(plVar11,plVar1,param_4);
        lVar13 = (**(code **)(*plVar11 + 0x88))(plVar11,uVar16,param_4);
        bVar18 = lVar12 < lVar13;
        break;
      case 3:
        uVar9 = (**(code **)(*plVar11 + 0x90))(plVar11,plVar1,param_4);
        uVar8 = (**(code **)(*plVar11 + 0x90))(plVar11,uVar16,param_4);
        bVar18 = uVar9 < uVar8;
        break;
      case 4:
        uVar14 = (**(code **)(*plVar11 + 0x98))(plVar11,plVar1,param_4);
        uVar15 = (**(code **)(*plVar11 + 0x98))(plVar11,uVar16,param_4);
        bVar18 = uVar14 < uVar15;
        break;
      default:
        local_e8[0] = 0;
        uVar16 = FUN_180193b80(local_90,2,
                               "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\text_format.cc"
                               ,0x683);
        uVar16 = FUN_180193d70(uVar16,"Invalid key for map field.");
        FUN_180193ca0(local_e8,uVar16);
        FUN_180193c40();
        goto LAB_1801cc622;
      case 7:
        bVar4 = (**(code **)(*plVar11 + 0xb0))(plVar11,plVar1,param_4);
        bVar5 = (**(code **)(*plVar11 + 0xb0))(plVar11,uVar16,param_4);
        bVar18 = bVar4 < bVar5;
        break;
      case 9:
        (**(code **)(*plVar11 + 0xb8))(plVar11,&local_d0,plVar1);
        (**(code **)(*plVar11 + 0xb8))(plVar11,&local_b0,uVar16,param_4);
        uVar3 = local_a0;
        uVar15 = local_b8;
        uVar14 = local_c0;
        puVar17 = (undefined1 *)CONCAT71(uStack_af,local_b0);
        _Buf2 = &local_b0;
        if (0xf < local_98) {
          _Buf2 = puVar17;
        }
        _Buf1 = &local_d0;
        if (0xf < local_b8) {
          _Buf1 = (undefined1 *)CONCAT71(uStack_cf,local_d0);
        }
        _Size = local_a0;
        if (local_c0 < local_a0) {
          _Size = local_c0;
        }
        if (_Size == 0) {
          uVar9 = 0;
        }
        else {
          uVar9 = memcmp(_Buf1,_Buf2,_Size);
          puVar17 = (undefined1 *)CONCAT71(uStack_af,local_b0);
        }
        if (uVar9 == 0) {
          if (uVar14 < uVar3) {
            uVar9 = 0xffffffff;
          }
          else {
            uVar9 = (uint)(uVar14 != uVar3);
          }
        }
        bVar18 = (int)uVar9 < 0;
        if (0xf < local_98) {
          operator_delete(puVar17);
          uVar15 = local_b8;
        }
        local_98 = 0xf;
        local_a0 = 0;
        local_b0 = 0;
        if (0xf < uVar15) {
          operator_delete((void *)CONCAT71(uStack_cf,local_d0));
        }
        local_b8 = 0xf;
        local_c0 = 0;
        local_d0 = 0;
      }
    } while (!bVar18);
LAB_1801cc622:
    param_1 = param_1 + lVar10 + 1;
    lVar10 = lVar2 + (-1 - lVar10);
  } while( true );
}

