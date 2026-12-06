
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18017d7b0(longlong *param_1,longlong param_2,longlong param_3)

{
  undefined4 uVar1;
  longlong *plVar2;
  undefined1 uVar3;
  void *pvVar4;
  char cVar5;
  int iVar6;
  uint uVar7;
  undefined8 uVar8;
  int *piVar9;
  undefined8 *puVar11;
  longlong lVar12;
  ulonglong uVar13;
  longlong lVar14;
  undefined1 auStack_2b8 [32];
  longlong **local_298;
  longlong *local_290;
  undefined8 *local_288;
  undefined8 *local_280;
  undefined8 *local_278;
  longlong *local_270;
  longlong **local_268;
  longlong **local_260;
  undefined8 local_258;
  void *local_250;
  undefined4 local_248;
  undefined1 local_244 [4];
  undefined8 local_240;
  ulonglong local_238;
  longlong *local_220;
  undefined8 uStack_218;
  undefined8 local_210;
  ulonglong local_208;
  longlong *local_1f0;
  undefined4 uStack_1e8;
  undefined4 uStack_1e4;
  longlong local_1e0;
  ulonglong local_1d8;
  void *local_1c0;
  undefined4 local_1b8;
  undefined1 local_1b4 [12];
  ulonglong local_1a8;
  longlong local_190;
  undefined4 local_188;
  undefined8 local_160;
  undefined4 local_158;
  longlong local_130;
  undefined4 local_128;
  undefined8 local_100;
  undefined4 local_f8;
  longlong *local_d0;
  undefined4 local_c8;
  undefined8 local_a0;
  undefined4 local_98;
  longlong *local_70;
  undefined4 local_68;
  ulonglong local_40;
  ulonglong uVar10;
  
  local_258 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_2b8;
  if (*(longlong *)(param_2 + 0x78) == 0) {
    uVar8 = FUN_1801c6ed0();
    *(undefined8 *)(param_2 + 0x78) = uVar8;
  }
  uVar10 = 0;
  if ((*(uint *)(param_3 + 0x10) >> 5 & 1) != 0) {
    uVar8 = *(undefined8 *)(param_3 + 0x30);
    local_298 = (longlong **)((ulonglong)local_298 & 0xffffffff00000000);
    FUN_180187180(param_1,&local_220,uVar8,*(undefined8 *)(param_2 + 8));
    iVar6 = (int)local_220;
    if ((int)local_220 == 0) {
      if (*(char *)(*param_1 + 0x29) == '\0') {
LAB_18017d85d:
        local_298 = *(longlong ***)(param_3 + 0x30);
        FUN_180176b10(param_1,*(undefined8 *)(param_2 + 8),param_3,3);
        return;
      }
      piVar9 = (int *)FUN_180187750(param_1,&local_220,uVar8,2);
      iVar6 = *piVar9;
      local_220 = *(longlong **)piVar9;
      uStack_218 = *(longlong *)(piVar9 + 2);
      if (iVar6 == 0) goto LAB_18017d85d;
    }
    if (iVar6 != 1) {
      uVar8 = FUN_18016e4c0(&local_1f0,&DAT_18020ca24,*(undefined8 *)(param_3 + 0x30));
      local_298 = (longlong **)FUN_18001f730(&local_250,uVar8,"\" is not a message type.");
      FUN_180176450(param_1,*(undefined8 *)(param_2 + 8),param_3,3);
      if (0xf < local_238) {
        operator_delete(local_250);
      }
      local_250 = (void *)((ulonglong)local_250 & 0xffffffffffffff00);
      goto LAB_18017d8f1;
    }
    *(longlong *)(param_2 + 0x50) = uStack_218;
    iVar6 = *(int *)(param_2 + 0x38);
    if (0 < *(int *)(uStack_218 + 0x68)) {
      lVar14 = *(longlong *)(uStack_218 + 0x70);
      uVar13 = uVar10;
      do {
        if ((*(int *)(lVar14 + uVar13) <= iVar6) && (iVar6 < *(int *)(lVar14 + 4 + uVar13))) {
          if (lVar14 + (longlong)(int)uVar10 * 8 != 0) goto LAB_18017daa5;
          break;
        }
        uVar7 = (int)uVar10 + 1;
        uVar10 = (ulonglong)uVar7;
        uVar13 = uVar13 + 8;
      } while ((int)uVar7 < *(int *)(uStack_218 + 0x68));
    }
    local_1c0 = (void *)FUN_1801af530(iVar6,local_1b4);
    lVar14 = -1;
    do {
      lVar14 = lVar14 + 1;
    } while (*(char *)((longlong)local_1c0 + lVar14) != '\0');
    local_1b8 = (undefined4)lVar14;
    plVar2 = *(longlong **)(*(longlong *)(param_2 + 0x50) + 8);
    local_70 = plVar2;
    if (0xf < (ulonglong)plVar2[3]) {
      local_70 = (longlong *)*plVar2;
    }
    local_68 = (undefined4)plVar2[2];
    local_1f0 = (longlong *)0x0;
    uStack_1e8 = 0xffffffff;
    local_220 = (longlong *)0x0;
    uStack_218 = CONCAT44(uStack_218._4_4_,0xffffffff);
    local_190 = 0;
    local_188 = 0xffffffff;
    local_a0 = 0;
    local_98 = 0xffffffff;
    local_100 = 0;
    local_f8 = 0xffffffff;
    local_160 = 0;
    local_158 = 0xffffffff;
    local_130 = 0;
    local_128 = 0xffffffff;
    local_d0 = (longlong *)0x0;
    local_c8 = 0xffffffff;
    local_260 = &local_1f0;
    local_268 = &local_220;
    local_270 = &local_190;
    local_278 = &local_a0;
    local_280 = &local_100;
    local_288 = &local_160;
    local_290 = &local_130;
    local_298 = &local_d0;
    local_298 = (longlong **)
                FUN_1801d9b20(&local_250,"\"$0\" does not declare $1 as an extension number.",
                              &local_70,&local_1c0);
    FUN_180176450(param_1,*(undefined8 *)(param_2 + 8),param_3,1);
    if (0xf < local_238) {
      operator_delete(local_250);
    }
  }
LAB_18017daa5:
  if ((*(longlong *)(param_2 + 0x58) != 0) && (*(int *)(param_2 + 0x40) != 1)) {
    local_298 = (longlong **)0x18020d768;
    FUN_1801765a0(param_1,*(undefined8 *)(param_2 + 8),param_3,0);
  }
  if ((*(uint *)(param_3 + 0x10) >> 4 & 1) == 0) {
    if ((*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_2 + 0x3c) * 4) == 10) ||
       (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_2 + 0x3c) * 4) == 8)) {
      local_298 = (longlong **)0x18020d868;
LAB_18017df63:
      uVar8 = 2;
      goto LAB_18017df6c;
    }
  }
  else {
    if ((*(int *)(param_3 + 0x38) == 0xe) || ((*(uint *)(param_3 + 0x10) >> 6 & 1) != 0)) {
      uVar3 = 1;
    }
    else {
      uVar3 = 0;
    }
    uVar8 = *(undefined8 *)(param_3 + 0x28);
    local_298 = (longlong **)CONCAT44(local_298._4_4_,1);
    FUN_180187180(param_1,&local_220,uVar8,*(undefined8 *)(param_2 + 8));
    iVar6 = (int)local_220;
    if ((int)local_220 == 0) {
      if (*(char *)(*param_1 + 0x29) != '\0') {
        piVar9 = (int *)FUN_180187750(param_1,&local_220,uVar8,uVar3);
        local_220 = *(longlong **)piVar9;
        uStack_218 = *(longlong *)(piVar9 + 2);
        iVar6 = *piVar9;
        if (*piVar9 != 0) goto LAB_18017dc02;
      }
      if (*(char *)(*param_1 + 0x2a) != '\0') {
LAB_18017dbdf:
        local_298 = *(longlong ***)(param_3 + 0x28);
        FUN_180176b10(param_1,*(undefined8 *)(param_2 + 8),param_3,2);
        return;
      }
      lVar14 = *(longlong *)(param_3 + 0x50);
      if (lVar14 == 0) {
        lVar14 = *(longlong *)(DAT_1802b18d8 + 0x50);
      }
      if (*(char *)(lVar14 + 0x53) == '\0') goto LAB_18017dbdf;
      local_238 = 0xf;
      local_240 = 0;
      local_250 = (void *)((ulonglong)local_250 & 0xffffffffffffff00);
      FUN_180006300(&local_250,"google.protobuf.Empty",
                    -(s_google_protobuf_Empty_18020a198[0] != '\0') & 0x15);
      puVar11 = (undefined8 *)FUN_180183b40(param_1,&local_1f0,&local_250);
      local_220 = (longlong *)*puVar11;
      uStack_218 = puVar11[1];
      if (0xf < local_238) {
        operator_delete(local_250);
      }
      iVar6 = (int)local_220;
      if ((int)local_220 == 0) goto LAB_18017dbdf;
    }
LAB_18017dc02:
    if ((*(uint *)(param_3 + 0x10) >> 3 & 1) == 0) {
      if (iVar6 == 1) {
        *(undefined4 *)(param_2 + 0x3c) = 0xb;
      }
      else {
        if (iVar6 != 4) {
          uVar8 = FUN_18016e4c0(&local_1f0,&DAT_18020ca24,*(undefined8 *)(param_3 + 0x28));
          local_298 = (longlong **)FUN_18001f730(&local_250,uVar8,"\" is not a type.");
          FUN_180176450(param_1,*(undefined8 *)(param_2 + 8),param_3,2);
          if (0xf < local_238) {
            operator_delete(local_250);
          }
          local_250 = (void *)((ulonglong)local_250 & 0xffffffffffffff00);
          goto LAB_18017d8f1;
        }
        *(undefined4 *)(param_2 + 0x3c) = 0xe;
      }
    }
    if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_2 + 0x3c) * 4) == 10) {
      if (iVar6 != 1) {
        uVar8 = FUN_18016e4c0(&local_1f0,&DAT_18020ca24,*(undefined8 *)(param_3 + 0x28));
        local_298 = (longlong **)FUN_18001f730(&local_250,uVar8,"\" is not a message type.");
        FUN_180176450(param_1,*(undefined8 *)(param_2 + 8),param_3,2);
        if (0xf < local_238) {
          operator_delete(local_250);
        }
        local_250 = (void *)((ulonglong)local_250 & 0xffffffffffffff00);
LAB_18017d8f1:
        local_238 = 0xf;
        local_240 = 0;
        if (0xf < local_1d8) {
          operator_delete(local_1f0);
        }
        return;
      }
      *(longlong *)(param_2 + 0x68) = uStack_218;
      if (*(char *)(param_2 + 0x80) == '\0') goto LAB_18017df7d;
      local_298 = (longlong **)0x18020d298;
      uVar8 = 4;
LAB_18017df6c:
      FUN_1801765a0(param_1,*(undefined8 *)(param_2 + 8),param_3,uVar8);
    }
    else {
      if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_2 + 0x3c) * 4) != 8) {
        local_298 = (longlong **)0x18020d838;
        goto LAB_18017df63;
      }
      if (iVar6 != 4) {
        uVar8 = FUN_18016e4c0(&local_1f0,&DAT_18020ca24,*(undefined8 *)(param_3 + 0x28));
        local_298 = (longlong **)FUN_18001f730(&local_250,uVar8,"\" is not an enum type.");
        FUN_180176450(param_1,*(undefined8 *)(param_2 + 8),param_3,2);
        if (0xf < local_238) {
          operator_delete(local_250);
        }
        local_250 = (void *)((ulonglong)local_250 & 0xffffffffffffff00);
        goto LAB_18017d8f1;
      }
      *(longlong *)(param_2 + 0x70) = uStack_218;
      if (*(char *)(uStack_218 + 0x28) != '\0') {
        *(undefined1 *)(param_2 + 0x80) = 0;
      }
      if (*(char *)(param_2 + 0x80) == '\0') {
        if (0 < *(int *)(uStack_218 + 0x2c)) {
          *(undefined8 *)(param_2 + 0x88) = *(undefined8 *)(uStack_218 + 0x30);
        }
      }
      else {
        cVar5 = FUN_1801d7f60(*(undefined8 *)(param_3 + 0x40));
        if (cVar5 == '\0') {
          local_298 = (longlong **)0x18020d7d8;
          uVar8 = 4;
          goto LAB_18017df6c;
        }
        local_298 = (longlong **)((ulonglong)local_298 & 0xffffffff00000000);
        FUN_180187180(param_1,&local_220,*(undefined8 *)(param_3 + 0x40),
                      *(undefined8 *)(*(longlong *)(param_2 + 0x70) + 8));
        if (((int)local_220 == 5) &&
           (*(longlong *)(uStack_218 + 0x18) == *(longlong *)(param_2 + 0x70))) {
          *(longlong *)(param_2 + 0x88) = uStack_218;
        }
        else {
          uVar8 = FUN_18016e4c0(&local_1c0,"Enum type \"",
                                *(undefined8 *)(*(longlong *)(param_2 + 0x70) + 8));
          uVar8 = FUN_18001f730(&local_220,uVar8,"\" has no value named \"");
          uVar8 = FUN_18016e480(&local_1f0,uVar8,*(undefined8 *)(param_3 + 0x40));
          local_298 = (longlong **)FUN_18001f730(&local_250,uVar8,&DAT_18020ce60);
          FUN_180176450(param_1,*(undefined8 *)(param_2 + 8),param_3,4);
          if (0xf < local_238) {
            operator_delete(local_250);
          }
          local_238 = 0xf;
          local_240 = 0;
          local_250 = (void *)((ulonglong)local_250 & 0xffffffffffffff00);
          if (0xf < local_1d8) {
            operator_delete(local_1f0);
          }
          local_1d8 = 0xf;
          local_1e0 = 0;
          local_1f0 = (longlong *)((ulonglong)local_1f0 & 0xffffffffffffff00);
          if (0xf < local_208) {
            operator_delete(local_220);
          }
          local_208 = 0xf;
          local_210 = 0;
          local_220 = (longlong *)((ulonglong)local_220 & 0xffffffffffffff00);
          if (0xf < local_1a8) {
            operator_delete(local_1c0);
          }
        }
      }
    }
  }
LAB_18017df7d:
  uStack_1e8 = *(undefined4 *)(param_2 + 0x38);
  local_220 = *(longlong **)(param_2 + 0x50);
  uStack_218 = CONCAT44(uStack_218._4_4_,uStack_1e8);
  uStack_1e4 = uStack_218._4_4_;
  local_1f0 = local_220;
  local_1e0 = param_2;
  FUN_180171610(param_1[0xc] + 0xc0,&local_220,&local_1f0,DAT_1802b1584);
  if ((char)uStack_218 == '\0') {
    uVar1 = *(undefined4 *)(param_2 + 0x38);
    lVar14 = *(longlong *)(param_2 + 0x50);
    puVar11 = (undefined8 *)FUN_180183870(param_1[0xc],lVar14,uVar1);
    if (*(char *)(param_2 + 0x44) == '\0') {
      plVar2 = (longlong *)*puVar11;
      local_1f0 = plVar2;
      if (0xf < (ulonglong)plVar2[3]) {
        local_1f0 = (longlong *)*plVar2;
      }
      uStack_1e8 = (undefined4)plVar2[2];
      plVar2 = *(longlong **)(lVar14 + 8);
      local_220 = plVar2;
      if (0xf < (ulonglong)plVar2[3]) {
        local_220 = (longlong *)*plVar2;
      }
      uStack_218 = CONCAT44(uStack_218._4_4_,(int)plVar2[2]);
      local_250 = (void *)FUN_1801af530(uVar1,local_244);
      lVar14 = -1;
      do {
        lVar14 = lVar14 + 1;
      } while (*(char *)((longlong)local_250 + lVar14) != '\0');
      local_248 = (undefined4)lVar14;
      local_70 = (longlong *)0x0;
      local_68 = 0xffffffff;
      local_d0 = (longlong *)0x0;
      local_c8 = 0xffffffff;
      local_130 = 0;
      local_128 = 0xffffffff;
      local_160 = 0;
      local_158 = 0xffffffff;
      local_100 = 0;
      local_f8 = 0xffffffff;
      local_a0 = 0;
      local_98 = 0xffffffff;
      local_190 = 0;
      local_188 = 0xffffffff;
      local_260 = &local_70;
      local_268 = &local_d0;
      local_270 = &local_130;
      local_278 = &local_160;
      local_280 = &local_100;
      local_288 = &local_a0;
      local_290 = &local_190;
      local_298 = &local_1f0;
      local_298 = (longlong **)
                  FUN_1801d9b20(&local_1c0,
                                "Field number $0 has already been used in \"$1\" by field \"$2\".",
                                &local_250,&local_220);
      FUN_180176450(param_1,*(undefined8 *)(param_2 + 8),param_3,1);
      pvVar4 = local_1c0;
    }
    else {
      plVar2 = (longlong *)puVar11[1];
      local_1f0 = plVar2;
      if (0xf < (ulonglong)plVar2[3]) {
        local_1f0 = (longlong *)*plVar2;
      }
      uStack_1e8 = (undefined4)plVar2[2];
      plVar2 = *(longlong **)(lVar14 + 8);
      local_220 = plVar2;
      if (0xf < (ulonglong)plVar2[3]) {
        local_220 = (longlong *)*plVar2;
      }
      uStack_218 = CONCAT44(uStack_218._4_4_,(int)plVar2[2]);
      local_250 = (void *)FUN_1801af530(uVar1,local_244);
      lVar14 = -1;
      do {
        lVar14 = lVar14 + 1;
      } while (*(char *)((longlong)local_250 + lVar14) != '\0');
      local_248 = (undefined4)lVar14;
      local_70 = (longlong *)0x0;
      local_68 = 0xffffffff;
      local_d0 = (longlong *)0x0;
      local_c8 = 0xffffffff;
      local_130 = 0;
      local_128 = 0xffffffff;
      local_160 = 0;
      local_158 = 0xffffffff;
      local_100 = 0;
      local_f8 = 0xffffffff;
      local_a0 = 0;
      local_98 = 0xffffffff;
      local_190 = 0;
      local_188 = 0xffffffff;
      local_260 = &local_70;
      local_268 = &local_d0;
      local_270 = &local_130;
      local_278 = &local_160;
      local_280 = &local_100;
      local_288 = &local_a0;
      local_290 = &local_190;
      local_298 = &local_1f0;
      local_298 = (longlong **)
                  FUN_1801d9b20(&local_1c0,
                                "Extension number $0 has already been used in \"$1\" by extension \"$2\"."
                                ,&local_250,&local_220);
      FUN_180176450(param_1,*(undefined8 *)(param_2 + 8),param_3,1);
      pvVar4 = local_1c0;
    }
  }
  else {
    if ((*(char *)(param_2 + 0x44) == '\0') ||
       (cVar5 = FUN_180176650(param_1[1],param_2), cVar5 != '\0')) goto LAB_18017e460;
    uVar1 = *(undefined4 *)(param_2 + 0x38);
    lVar14 = *(longlong *)(param_2 + 0x50);
    lVar12 = FUN_1801834f0(param_1[1],lVar14,uVar1);
    plVar2 = (longlong *)**(undefined8 **)(lVar12 + 0x30);
    local_190 = (longlong)plVar2;
    if (0xf < (ulonglong)plVar2[3]) {
      local_190 = *plVar2;
    }
    local_188 = (undefined4)plVar2[2];
    plVar2 = *(longlong **)(lVar12 + 8);
    local_1f0 = plVar2;
    if (0xf < (ulonglong)plVar2[3]) {
      local_1f0 = (longlong *)*plVar2;
    }
    uStack_1e8 = (undefined4)plVar2[2];
    plVar2 = *(longlong **)(lVar14 + 8);
    local_220 = plVar2;
    if (0xf < (ulonglong)plVar2[3]) {
      local_220 = (longlong *)*plVar2;
    }
    uStack_218 = CONCAT44(uStack_218._4_4_,(int)plVar2[2]);
    local_1c0 = (void *)FUN_1801af530(uVar1,local_1b4);
    lVar14 = -1;
    do {
      lVar14 = lVar14 + 1;
    } while (*(char *)((longlong)local_1c0 + lVar14) != '\0');
    local_1b8 = (undefined4)lVar14;
    local_70 = (longlong *)0x0;
    local_68 = 0xffffffff;
    local_d0 = (longlong *)0x0;
    local_c8 = 0xffffffff;
    local_130 = 0;
    local_128 = 0xffffffff;
    local_160 = 0;
    local_158 = 0xffffffff;
    local_100 = 0;
    local_f8 = 0xffffffff;
    local_a0 = 0;
    local_98 = 0xffffffff;
    local_260 = &local_70;
    local_268 = &local_d0;
    local_270 = &local_130;
    local_278 = &local_160;
    local_280 = &local_100;
    local_288 = &local_a0;
    local_290 = &local_190;
    local_298 = &local_1f0;
    FUN_1801d9b20(&local_250,
                  "Extension number $0 has already been used in \"$1\" by extension \"$2\" defined in $3."
                  ,&local_1c0,&local_220);
    local_298 = &local_250;
    FUN_180177aa0(param_1,*(undefined8 *)(param_2 + 8),param_3,1);
    pvVar4 = local_250;
    local_1a8 = local_238;
  }
  if (0xf < local_1a8) {
    operator_delete(pvVar4);
  }
LAB_18017e460:
  FUN_180176750(param_1[0xc],param_2);
  return;
}

