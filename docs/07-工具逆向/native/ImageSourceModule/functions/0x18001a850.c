// rea decompile_all
// name: CMyAlgorithmManager::StringSplitVector
// address: 0x18001a850
// body: available
// range: 0x18001a850-0x18001ac19 inclusive
// range: 0x18001ac29-0x18001ac4b inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* public: int __cdecl CMyAlgorithmManager::StringSplitVector(class std::basic_string<char,struct
   std::char_traits<char>,class std::allocator<char> >,char const * __ptr64,class std::vector<class
   std::basic_string<char,struct std::char_traits<char>,class std::allocator<char> >,class
   std::allocator<class std::basic_string<char,struct std::char_traits<char>,class
   std::allocator<char> > > > & __ptr64) __ptr64 */

int __thiscall
CMyAlgorithmManager::StringSplitVector
          (CMyAlgorithmManager *this,longlong *param_2,char *param_3,ulonglong *param_4)

{
  void **ppvVar1;
  size_t _MaxCount;
  longlong lVar2;
  void **ppvVar3;
  longlong *plVar4;
  void *pvVar5;
  longlong *plVar6;
  char *pcVar7;
  ulonglong uVar8;
  ulonglong *_Buf;
  ulonglong uVar9;
  undefined1 auStack_108 [48];
  longlong *local_d8;
  CMyAlgorithmManager *local_d0;
  longlong *local_c8;
  ulonglong *local_c0;
  undefined8 local_b8;
  longlong *local_b0;
  void *local_a8 [2];
  void *local_98;
  void *local_90;
  ulonglong local_88 [2];
  size_t local_78;
  ulonglong local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
                    /* 0x1a850  46
                       ?StringSplitVector@CMyAlgorithmManager@@QEAAHV?$basic_string@DU?$char_traits@D@std@@V?$allocator@D@2@@std@@PEBDAEAV?$vector@V?$basic_string@DU?$char_traits@D@std@@V?$allocator@D@2@@std@@V?$allocator@V?$basic_string@DU?$char_traits@D@std@@V?$allocator@D@2@@std@@@2@@3@@Z
                        */
  local_b8 = 0xfffffffffffffffe;
  local_48 = DAT_18003c000 ^ (ulonglong)auStack_108;
  local_70 = 0xf;
  uVar9 = 0;
  local_78 = 0;
  local_88[0]._0_1_ = 0;
  uVar8 = uVar9;
  if (*param_3 != '\0') {
    uVar8 = 0xffffffffffffffff;
    do {
      uVar8 = uVar8 + 1;
    } while (param_3[uVar8] != '\0');
  }
  local_d0 = this;
  local_c0 = param_4;
  local_b0 = param_2;
  FUN_180001aa0(local_88,param_3,uVar8);
  local_90 = (void *)0xf;
  local_98 = (void *)0x0;
  local_a8[0] = (void *)((ulonglong)local_a8[0] & 0xffffffffffffff00);
  FUN_180001aa0((ulonglong *)local_a8,&DAT_18002d7f2,0);
  FUN_180024da0(param_4);
  lVar2 = FUN_180023b80(param_2,local_88,0);
LAB_18001a923:
  do {
    if (lVar2 == -1) {
      if (uVar9 < *(uint *)(param_2 + 2)) {
        ppvVar3 = (void **)FUN_180023c50(param_2,(longlong *)local_68,uVar9,
                                         *(uint *)(param_2 + 2) - uVar9);
        if (local_a8 != ppvVar3) {
          if ((void *)0xf < local_90) {
            operator_delete(local_a8[0]);
          }
          local_90 = (void *)0xf;
          local_98 = (void *)0x0;
          local_a8[0] = (void *)((ulonglong)local_a8[0] & 0xffffffffffffff00);
          FUN_180001c70(local_a8,ppvVar3);
        }
        if (0xf < local_50) {
          operator_delete(local_68[0]);
        }
        FUN_180024cd0(param_4,(longlong *)local_a8);
      }
      if ((void *)0xf < local_90) {
        operator_delete(local_a8[0]);
      }
      local_90 = (void *)0xf;
      local_98 = (void *)0x0;
      local_a8[0] = (void *)((ulonglong)local_a8[0] & 0xffffffffffffff00);
      if (0xf < local_70) {
        operator_delete((void *)CONCAT71(local_88[0]._1_7_,(undefined1)local_88[0]));
      }
      if (0xf < (ulonglong)param_2[3]) {
        operator_delete((void *)*param_2);
      }
      param_2[3] = 0xf;
      param_2[2] = 0;
      *(undefined1 *)param_2 = 0;
      return 0;
    }
    ppvVar3 = (void **)FUN_180023c50(param_2,(longlong *)local_68,uVar9,lVar2 - uVar9);
    if (local_a8 != ppvVar3) {
      if ((void *)0xf < local_90) {
        operator_delete(local_a8[0]);
      }
      local_90 = (void *)0xf;
      local_98 = (void *)0x0;
      local_a8[0] = (void *)((ulonglong)local_a8[0] & 0xffffffffffffff00);
      if (ppvVar3[3] < (void *)0x10) {
        if ((longlong)ppvVar3[2] + 1U != 0) {
          memmove(local_a8,ppvVar3,(longlong)ppvVar3[2] + 1U);
        }
      }
      else {
        local_a8[0] = *ppvVar3;
        *ppvVar3 = (void *)0x0;
      }
      local_98 = ppvVar3[2];
      local_90 = ppvVar3[3];
      ppvVar3[3] = (void *)0xf;
      ppvVar3[2] = (void *)0x0;
      *(undefined1 *)ppvVar3 = 0;
    }
    if (0xf < local_50) {
      operator_delete(local_68[0]);
    }
    ppvVar3 = (void **)param_4[1];
    if ((local_a8 < ppvVar3) && (ppvVar1 = (void **)*param_4, ppvVar1 <= local_a8)) {
      if (ppvVar3 == (void **)param_4[2]) {
        FUN_180025d60((longlong *)param_4);
      }
      uVar9 = *param_4;
      local_d8 = (longlong *)param_4[1];
      local_c8 = local_d8;
      if (local_d8 != (longlong *)0x0) {
        local_d8[3] = 0xf;
        local_d8[2] = 0;
        *(undefined1 *)local_d8 = 0;
        FUN_180001ce0(local_d8,(longlong *)
                               (((longlong)local_a8 - (longlong)ppvVar1 & 0xffffffffffffffe0U) +
                               uVar9),0,0xffffffffffffffff);
      }
    }
    else {
      if (ppvVar3 == (void **)param_4[2]) {
        FUN_180025d60((longlong *)param_4);
      }
      local_d8 = (longlong *)param_4[1];
      local_c8 = local_d8;
      if (local_d8 != (longlong *)0x0) {
        local_d8[3] = 0xf;
        local_d8[2] = 0;
        *(undefined1 *)local_d8 = 0;
        FUN_180001ce0(local_d8,(longlong *)local_a8,0,0xffffffffffffffff);
      }
    }
    _MaxCount = local_78;
    param_4[1] = param_4[1] + 0x20;
    uVar9 = lVar2 + 1;
    _Buf = local_88;
    if (0xf < local_70) {
      _Buf = (ulonglong *)CONCAT71(local_88[0]._1_7_,(undefined1)local_88[0]);
    }
    if ((local_78 != 0) && (uVar8 = param_2[2], uVar9 < uVar8)) {
      plVar6 = param_2;
      if (0xf < (ulonglong)param_2[3]) {
        plVar6 = (longlong *)*param_2;
      }
      plVar4 = param_2;
      if (0xf < (ulonglong)param_2[3]) {
        plVar4 = (longlong *)*param_2;
      }
      for (pcVar7 = (char *)((longlong)plVar4 + uVar9); pcVar7 < (char *)((longlong)plVar6 + uVar8);
          pcVar7 = pcVar7 + 1) {
        if ((_MaxCount != 0) &&
           (pvVar5 = memchr(_Buf,(int)*pcVar7,_MaxCount), pvVar5 != (void *)0x0)) {
          plVar6 = param_2;
          if (0xf < (ulonglong)param_2[3]) {
            plVar6 = (longlong *)*param_2;
          }
          lVar2 = (longlong)pcVar7 - (longlong)plVar6;
          goto LAB_18001a923;
        }
      }
    }
    lVar2 = -1;
  } while( true );
}

