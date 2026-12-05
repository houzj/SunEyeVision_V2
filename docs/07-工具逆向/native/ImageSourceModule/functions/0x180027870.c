// rea decompile_all
// name: FUN_180027870
// address: 0x180027870
// body: available
// range: 0x180027870-0x18002792a inclusive
// range: 0x180027930-0x180027ba0 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180027870(undefined8 *param_1,_Container_base0 *param_2,_Container_base0 *param_3,
                  undefined *param_4)

{
  undefined8 uVar1;
  _Container_base0 *this;
  char cVar2;
  _Container_base0 *p_Var3;
  _Container_base0 *p_Var4;
  _Container_base0 *p_Var5;
  _Container_base0 *p_Var6;
  _Container_base0 *p_Var7;
  _Container_base0 *p_Var8;
  _Container_base0 *p_Var9;
  _Container_base0 *p_Var10;
  
  p_Var3 = param_2 + (((longlong)param_3 - (longlong)param_2 >> 5) -
                      ((longlong)param_3 - (longlong)param_2 >> 0x3f) >> 1) * 0x20;
  FUN_1800280b0((undefined8 *)param_2,(undefined8 *)p_Var3,(undefined8 *)(param_3 + -0x20),param_4);
  p_Var9 = p_Var3;
  while (p_Var7 = p_Var9, param_2 < p_Var7) {
    p_Var9 = p_Var7 + -0x20;
    cVar2 = (*(code *)param_4)(p_Var9,p_Var7);
    if ((cVar2 != '\0') || (cVar2 = (*(code *)param_4)(p_Var7,p_Var9), cVar2 != '\0')) break;
  }
  do {
    p_Var3 = p_Var3 + 0x20;
    p_Var8 = p_Var3;
    p_Var9 = p_Var7;
    if (param_3 <= p_Var3) break;
    cVar2 = (*(code *)param_4)(p_Var3,p_Var7);
    if ((cVar2 != '\0') || (cVar2 = (*(code *)param_4)(p_Var7,p_Var3), cVar2 != '\0')) break;
  } while( true );
LAB_180027935:
  this = p_Var7;
  p_Var10 = p_Var9;
  p_Var6 = p_Var8;
  p_Var4 = p_Var3;
  if (p_Var8 < param_3) {
    p_Var5 = p_Var3 + -8;
    do {
      cVar2 = (*(code *)param_4)(p_Var7,p_Var8);
      p_Var4 = p_Var3;
      p_Var6 = p_Var5;
      if (cVar2 == '\0') {
        cVar2 = (*(code *)param_4)(p_Var8,p_Var7);
        p_Var6 = p_Var8;
        if (cVar2 != '\0') break;
        p_Var6 = p_Var5 + 0x20;
        p_Var4 = p_Var3 + 0x20;
        if ((p_Var3 != p_Var8) && (p_Var5 + 8 != p_Var8)) {
          FUN_180028a50((undefined8 *)(p_Var5 + 8),(undefined8 *)p_Var8);
          uVar1 = *(undefined8 *)(p_Var5 + 0x18);
          *(undefined8 *)(p_Var5 + 0x18) = *(undefined8 *)(p_Var8 + 0x10);
          *(undefined8 *)(p_Var8 + 0x10) = uVar1;
          uVar1 = *(undefined8 *)p_Var6;
          *(undefined8 *)p_Var6 = *(undefined8 *)(p_Var8 + 0x18);
          *(undefined8 *)(p_Var8 + 0x18) = uVar1;
        }
      }
      p_Var8 = p_Var8 + 0x20;
      p_Var3 = p_Var4;
      p_Var5 = p_Var6;
      p_Var6 = p_Var8;
    } while (p_Var8 < param_3);
  }
  do {
    if (p_Var9 <= param_2) break;
    p_Var7 = p_Var10 + -0x20;
    cVar2 = (*(code *)param_4)(p_Var7,this);
    p_Var3 = this;
    if (cVar2 == '\0') {
      cVar2 = (*(code *)param_4)(this,p_Var7);
      if (cVar2 != '\0') break;
      p_Var3 = this + -0x20;
      if (p_Var3 != p_Var7) {
        FUN_180028a50((undefined8 *)p_Var3,(undefined8 *)p_Var7);
        uVar1 = *(undefined8 *)(this + -0x10);
        *(undefined8 *)(this + -0x10) = *(undefined8 *)(p_Var10 + -0x10);
        *(undefined8 *)(p_Var10 + -0x10) = uVar1;
        uVar1 = *(undefined8 *)(this + -8);
        *(undefined8 *)(this + -8) = *(undefined8 *)(p_Var10 + -8);
        *(undefined8 *)(p_Var10 + -8) = uVar1;
      }
    }
    p_Var9 = p_Var9 + -0x20;
    this = p_Var3;
    p_Var10 = p_Var7;
  } while( true );
  if (p_Var9 == param_2) {
    if (p_Var6 == param_3) {
      *param_1 = this;
      param_1[1] = p_Var4;
      return;
    }
    if ((p_Var4 != p_Var6) && (this != p_Var4)) {
      FUN_180028a50((undefined8 *)this,(undefined8 *)p_Var4);
      uVar1 = *(undefined8 *)(this + 0x10);
      *(undefined8 *)(this + 0x10) = *(undefined8 *)(p_Var4 + 0x10);
      *(undefined8 *)(p_Var4 + 0x10) = uVar1;
      uVar1 = *(undefined8 *)(this + 0x18);
      *(undefined8 *)(this + 0x18) = *(undefined8 *)(p_Var4 + 0x18);
      *(undefined8 *)(p_Var4 + 0x18) = uVar1;
    }
    p_Var3 = p_Var4 + 0x20;
    p_Var7 = this + 0x20;
    p_Var8 = p_Var6 + 0x20;
    if (this != p_Var6) {
      std::_Container_base0::_Swap_all(this,p_Var6);
      FUN_180028a50((undefined8 *)this,(undefined8 *)p_Var6);
      uVar1 = *(undefined8 *)(this + 0x10);
      *(undefined8 *)(this + 0x10) = *(undefined8 *)(p_Var6 + 0x10);
      *(undefined8 *)(p_Var6 + 0x10) = uVar1;
      uVar1 = *(undefined8 *)(this + 0x18);
      *(undefined8 *)(this + 0x18) = *(undefined8 *)(p_Var6 + 0x18);
      *(undefined8 *)(p_Var6 + 0x18) = uVar1;
    }
  }
  else {
    p_Var10 = p_Var9 + -0x20;
    if (p_Var6 == param_3) {
      p_Var7 = this + -0x20;
      if (p_Var10 != p_Var7) {
        std::_Container_base0::_Swap_all(p_Var10,p_Var7);
        FUN_180028a50((undefined8 *)p_Var10,(undefined8 *)p_Var7);
        uVar1 = *(undefined8 *)(p_Var9 + -0x10);
        *(undefined8 *)(p_Var9 + -0x10) = *(undefined8 *)(this + -0x10);
        *(undefined8 *)(this + -0x10) = uVar1;
        uVar1 = *(undefined8 *)(p_Var9 + -8);
        *(undefined8 *)(p_Var9 + -8) = *(undefined8 *)(this + -8);
        *(undefined8 *)(this + -8) = uVar1;
      }
      p_Var3 = p_Var4 + -0x20;
      p_Var8 = p_Var6;
      p_Var9 = p_Var10;
      if (p_Var7 != p_Var3) {
        std::_Container_base0::_Swap_all(p_Var7,p_Var3);
        FUN_180028a50((undefined8 *)p_Var7,(undefined8 *)p_Var3);
        uVar1 = *(undefined8 *)(this + -0x10);
        *(undefined8 *)(this + -0x10) = *(undefined8 *)(p_Var4 + -0x10);
        *(undefined8 *)(p_Var4 + -0x10) = uVar1;
        uVar1 = *(undefined8 *)(this + -8);
        *(undefined8 *)(this + -8) = *(undefined8 *)(p_Var4 + -8);
        *(undefined8 *)(p_Var4 + -8) = uVar1;
      }
    }
    else {
      if (p_Var6 != p_Var10) {
        std::_Container_base0::_Swap_all(p_Var6,p_Var10);
        FUN_180028a50((undefined8 *)p_Var6,(undefined8 *)p_Var10);
        uVar1 = *(undefined8 *)(p_Var6 + 0x10);
        *(undefined8 *)(p_Var6 + 0x10) = *(undefined8 *)(p_Var9 + -0x10);
        *(undefined8 *)(p_Var9 + -0x10) = uVar1;
        uVar1 = *(undefined8 *)(p_Var6 + 0x18);
        *(undefined8 *)(p_Var6 + 0x18) = *(undefined8 *)(p_Var9 + -8);
        *(undefined8 *)(p_Var9 + -8) = uVar1;
      }
      p_Var7 = this;
      p_Var3 = p_Var4;
      p_Var8 = p_Var6 + 0x20;
      p_Var9 = p_Var10;
    }
  }
  goto LAB_180027935;
}

