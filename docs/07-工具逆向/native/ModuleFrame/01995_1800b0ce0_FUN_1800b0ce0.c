
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800b0ce0(longlong *param_1)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  int iVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  longlong lVar11;
  longlong *plVar12;
  basic_ostream<char,struct_std::char_traits<char>_> *pbVar13;
  undefined8 uVar14;
  basic_ostream<char,std::char_traits<char>_> *this;
  __uint64 _Var15;
  undefined1 auStack_198 [32];
  undefined4 local_178;
  undefined8 *local_170;
  undefined8 local_168;
  int iStack_15c;
  longlong local_158 [2];
  basic_ostream<char,std::char_traits<char>_> local_148 [8];
  undefined **local_140;
  basic_iostream<char,std::char_traits<char>_> local_138 [16];
  undefined8 *local_128;
  undefined8 *local_120;
  undefined8 *local_100;
  undefined4 *local_e8;
  undefined8 local_d8;
  uint local_d0;
  basic_ios<char,std::char_traits<char>_> local_c0 [104];
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
  local_168 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_198;
  FUN_180090320(local_158);
  FUN_180037640(local_148,"memory pool for process: ");
  _Var15 = 0;
  puVar5 = (undefined8 *)*param_1;
  puVar6 = (undefined8 *)*puVar5;
  while (puVar6 != puVar5) {
    puVar7 = (undefined8 *)puVar6[5];
    puVar8 = (undefined8 *)*puVar7;
    while (puVar8 != puVar7) {
      puVar9 = (undefined8 *)puVar8[5];
      for (puVar10 = (undefined8 *)*puVar9; puVar10 != puVar9; puVar10 = (undefined8 *)*puVar10) {
        pbVar13 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(local_148,puVar10[3])
        ;
        FUN_180037640(pbVar13,&DAT_18022902c);
        _Var15 = _Var15 + puVar10[3];
      }
      if (*(char *)((longlong)puVar8 + 0x19) == '\0') {
        puVar9 = (undefined8 *)puVar8[2];
        if (*(char *)((longlong)puVar9 + 0x19) == '\0') {
          cVar3 = *(char *)((longlong)*puVar9 + 0x19);
          puVar8 = puVar9;
          puVar9 = (undefined8 *)*puVar9;
          while (cVar3 == '\0') {
            cVar3 = *(char *)((longlong)*puVar9 + 0x19);
            puVar8 = puVar9;
            puVar9 = (undefined8 *)*puVar9;
          }
        }
        else {
          cVar3 = *(char *)((longlong)puVar8[1] + 0x19);
          puVar10 = (undefined8 *)puVar8[1];
          puVar9 = puVar8;
          while ((puVar8 = puVar10, cVar3 == '\0' && (puVar9 == (undefined8 *)puVar8[2]))) {
            cVar3 = *(char *)((longlong)puVar8[1] + 0x19);
            puVar10 = (undefined8 *)puVar8[1];
            puVar9 = puVar8;
          }
        }
      }
    }
    if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
      puVar7 = (undefined8 *)puVar6[2];
      if (*(char *)((longlong)puVar7 + 0x19) == '\0') {
        cVar3 = *(char *)((longlong)*puVar7 + 0x19);
        puVar6 = puVar7;
        puVar7 = (undefined8 *)*puVar7;
        while (cVar3 == '\0') {
          cVar3 = *(char *)((longlong)*puVar7 + 0x19);
          puVar6 = puVar7;
          puVar7 = (undefined8 *)*puVar7;
        }
      }
      else {
        cVar3 = *(char *)((longlong)puVar6[1] + 0x19);
        puVar8 = (undefined8 *)puVar6[1];
        puVar7 = puVar6;
        while ((puVar6 = puVar8, cVar3 == '\0' && (puVar7 == (undefined8 *)puVar6[2]))) {
          cVar3 = *(char *)((longlong)puVar6[1] + 0x19);
          puVar8 = (undefined8 *)puVar6[1];
          puVar7 = puVar6;
        }
      }
    }
  }
  uVar14 = FUN_180037640(local_148,&DAT_180229030);
  this = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(uVar14,"total size is: ");
  pbVar13 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(this,_Var15);
  FUN_180037640(pbVar13," bytes");
  if ((DAT_1802b2218 & 1) == 0) {
    DAT_1802b2218 = DAT_1802b2218 | 1;
    _DAT_1802b2230 = 1;
    DAT_1802b2238 = 0;
    DAT_1802b2240 = (longlong *)0x0;
    uRam00000001802b2248 = 0;
    DAT_1802b2250 = 0;
    uRam00000001802b2258 = 0;
    DAT_1802b2260 = 0;
    uRam00000001802b2268 = 0;
    _DAT_1802b2270 = 0;
    atexit(thunk_FUN_18001da80);
  }
  plVar12 = DAT_1802b2240;
  lVar11 = DAT_1802b2238;
  if (DAT_1802b2240 != (longlong *)0x0) {
    LOCK();
    *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
    UNLOCK();
  }
  if (lVar11 == 0) {
    if (plVar12 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar12 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar12)(plVar12);
        LOCK();
        piVar2 = (int *)((longlong)plVar12 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar12 + 8))(plVar12);
        }
      }
    }
  }
  else {
    iVar4 = *(int *)(lVar11 + 0x40);
    if (plVar12 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar12 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar12)(plVar12);
        LOCK();
        piVar2 = (int *)((longlong)plVar12 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar12 + 8))(plVar12);
        }
      }
    }
    if (iVar4 < 3) {
      local_170 = (undefined8 *)FUN_1800903d0(local_158,local_58);
      if (0xf < (ulonglong)local_170[3]) {
        local_170 = (undefined8 *)*local_170;
      }
      if ((DAT_1802b2218 & 1) == 0) {
        DAT_1802b2218 = DAT_1802b2218 | 1;
        _DAT_1802b2230 = 1;
        DAT_1802b2238 = 0;
        DAT_1802b2240 = (longlong *)0x0;
        uRam00000001802b2248 = 0;
        DAT_1802b2250 = 0;
        uRam00000001802b2258 = 0;
        DAT_1802b2260 = 0;
        uRam00000001802b2268 = 0;
        _DAT_1802b2270 = 0;
        atexit(thunk_FUN_18001da80);
      }
      local_178 = 0x134;
      FUN_180015b40(&DAT_1802b2230,2);
      if (0xf < local_40) {
        operator_delete(local_58[0]);
      }
    }
  }
  *(undefined ***)((longlong)local_158 + (longlong)*(int *)(local_158[0] + 4)) =
       std::basic_stringstream<char,std::char_traits<char>,std::allocator<char>_>::vftable;
  *(int *)((longlong)&iStack_15c + (longlong)*(int *)(local_158[0] + 4)) =
       *(int *)(local_158[0] + 4) + -0x98;
  local_140 = std::basic_stringbuf<char,std::char_traits<char>,std::allocator<char>_>::vftable;
  if ((local_d0 & 1) != 0) {
    operator_delete((void *)*local_128);
  }
  std::basic_streambuf<char,std::char_traits<char>_>::setg
            ((basic_streambuf<char,std::char_traits<char>_> *)&local_140,(char *)0x0,(char *)0x0,
             (char *)0x0);
  *local_120 = 0;
  *local_100 = 0;
  *local_e8 = 0;
  local_d8 = 0;
  local_d0 = local_d0 & 0xfffffffe;
  std::basic_streambuf<char,std::char_traits<char>_>::~basic_streambuf<char,std::char_traits<char>_>
            ((basic_streambuf<char,std::char_traits<char>_> *)&local_140);
  std::basic_iostream<char,std::char_traits<char>_>::~basic_iostream<char,std::char_traits<char>_>
            (local_138);
  std::basic_ios<char,std::char_traits<char>_>::~basic_ios<char,std::char_traits<char>_>(local_c0);
  return;
}

